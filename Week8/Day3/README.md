# D38 发布缺口

第 8 周 · 第 3 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-8-周)

[上一天：复用前的检查](../Day2/README.md) · [课程目录](../../README.md) · [下一天：消费循环的进度](../Day4/README.md)

> **先预测**　A 拿到序号 0，B 拿到 1，只有 B 发布了。读者从 0 开始按序读，能读到 1 吗？先猜游标和两格的可用状态。

## 开始前

昨天只有一人发号，今天分别追踪已申请的序号、单格发布状态和连续可读范围。先在 [Program.cs](Program.cs) 直接操作序号器，用固定调用顺序模拟两个写者，不必依赖线程调度。

写好后，从仓库根目录运行 [MultiSequencerLab](MultiSequencerLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week8/Day3/MultiSequencerLab.csproj
```

## 先发布 1，再补发 0

A 取得 0，B 取得 1。B 比 A 先写完。假如消费者只看最高申请号，它可能读到还没写完的第 0 格。把纸分成三列，依次记下“已预留到哪一号”“0 和 1 各自能否读取”“从 0 起能连续读到哪一号”。下面只演示号码，**没有实际订单、消费者或回绕**，不能照搬成生产流水线。

```csharp
using Disruptor;

var seq = new MultiProducerSequencer(4);
long a = seq.Next();
long b = seq.Next();
try
{
    seq.Publish(b);
    Console.WriteLine($"{seq.Cursor} {seq.IsAvailable(a)} {seq.IsAvailable(b)}");
    Console.WriteLine(seq.GetHighestPublishedSequence(a, b));
}
finally { seq.Publish(a); }
Console.WriteLine(seq.GetHighestPublishedSequence(a, b));
```

1. 用顶级语句替换空入口，把三次输出依次标成“游标与单格可用性”“只发布 B 时的连续上界”“补上 A 后的连续上界”。`IsAvailable` 只问指定位置，`GetHighestPublishedSequence` 从第一个想读的号开始，一遇缺口就停。
2. 找到 `_cursor.AddAndGet` 和 `CompareAndSet` 两处。6.0.1 中多写者的 `Next` 先用原子加法预留，必要时等容量。`TryNext` 先检查容量，再尝试比较交换，冲突后重试。回忆[第 8 天](../../Week2/Day3/README.md)。
3. 在源码中找圈次标记。序号 0 和 4 下标相同，上一圈的“已发布”不能用于这一圈。把圈次标记画在每个下标旁边，再用下方的思考题检查连续范围。

### 源码定位

- [MultiProducerSequencer.cs：申请](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/MultiProducerSequencer.cs#L142-L227)：`NextInternal` 的 `_cursor.AddAndGet(n)` 与 `NextInternalOnWrapPointReached`；`TryNextInternal` 的 `HasAvailableCapacity` 与 `_cursor.CompareAndSet`。到 [Sequence.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Sequence.cs) 核实各自的 `Interlocked` 调用。
- [发布和可用性](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/MultiProducerSequencer.cs#L240-L312)：`Publish` → `CalculateIndex` / `CalculateAvailabilityFlag` → `SetAvailableBufferValue`。对照 `_indexMask`、`_indexShift` 和 `IsAvailable` 对 `_availableBufferPointer` 指向标记的读写。
- [SequenceBarrier.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SequenceBarrier.cs)：搜 `WaitFor` 和 `GetHighestPublishedSequence`，回到上一文件看 `lowerBound`、首次不可用处和循环结束两种返回值。

**想一想**　在 `seq.Publish(b)` 后、`seq.Publish(a)` 前，日志同时出现 `Cursor == 1` 和连续上界 `-1`。这两个数字各回答什么问题？若改为从 4 开始检查到 6，只有 4 和 6 已发布，返回值又是多少？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　第一次输出 `1 False True`，连续上界为 -1，补发 0 后上界变为 1。能指出 `IsAvailable(b)` 为真和从 a 开始连续可读之间的区别。

**参考思路**　游标 1 说明已经预留到序号 1。读者要从 0 开始，而 0 尚未发布，所以连续上界是起点减一，即 -1。第二个例子在 5 遇到缺口，因此返回 4，不能越过 5 直接消费 6。

</details>

[上一天：复用前的检查](../Day2/README.md) · [课程目录](../../README.md) · [下一天：消费循环的进度](../Day4/README.md)
