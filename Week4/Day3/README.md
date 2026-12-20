# 第 8 周｜源码走读三：后面的单先写好

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 8 周阅读](../../阅读资料.md#第-8-周)

## 开始前

昨天只有一人发号，今天要区分三个问题：号分给谁了、哪一格写好了、从下一笔起能连续读到哪。先在 [Program.cs](Program.cs) 直接操作序号器，用固定调用顺序模拟两个写者，不必依赖线程调度。

从仓库根目录运行 [MultiSequencerLab](MultiSequencerLab.csproj)：

```powershell
dotnet run -c Release --project ./Week4/Day3/MultiSequencerLab.csproj
```

## D38 发布缺口

第 8 周 · 第 3 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-8-周)

A 取得 0，B 取得 1。B 比 A 先写完。假如消费者只看最高申请号，它可能读到还没写完的第 0 格。下面只演示号码，**没有实际订单、消费者或回绕**，不能照搬成生产流水线。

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

1. 用顶级语句替换空入口，先预测每行。`IsAvailable` 只问指定位置，`GetHighestPublishedSequence` 从第一个想读的号开始，一遇缺口就停。
2. 找到 `_cursor.AddAndGet` 和 `CompareAndSet` 两处。6.0.1 中多写者的 `Next` 先用原子加法预留，必要时等容量；`TryNext` 先检查容量，再尝试比较交换，冲突后重试。回忆[第 8 天](../../Week1/Day2/README.md#d08-原子操作)。
3. 在源码中找圈次标记。序号 0 和 4 下标相同，上一圈的“已发布”不能用于这一圈。再手算一个例子：从 4 开始要读到 6，只有 4 和 6 已发布。

### 源码定位

- [MultiProducerSequencer.cs：申请](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/MultiProducerSequencer.cs#L142-L227)：`NextInternal` 的 `_cursor.AddAndGet(n)` 与 `NextInternalOnWrapPointReached`；`TryNextInternal` 的 `HasAvailableCapacity` 与 `_cursor.CompareAndSet`。到 [Sequence.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Sequence.cs) 核实各自的 `Interlocked` 调用。
- [发布和可用性](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/MultiProducerSequencer.cs#L240-L312)：`Publish` → `CalculateIndex` / `CalculateAvailabilityFlag` → `SetAvailableBufferValue`。对照 `_indexMask`、`_indexShift` 和 `IsAvailable` 对 `_availableBufferPointer` 指向标记的读写。
- [SequenceBarrier.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SequenceBarrier.cs)：搜 `WaitFor` 和 `GetHighestPublishedSequence`，回到上一文件看 `lowerBound`、首次不可用处和循环结束两种返回值。

**过关**：预期 `1 False True`，连续上界先是 -1，补齐后为 1；手算例子的上界是 4。若只检查最高号，无法解释为什么不能读。

**想一想：多生产者下 `Cursor == 1` 究竟能证明什么？**

<details>
<summary>先自己回答，再展开</summary>

该例中已经预留到序号 1。它不保证 0 或 1 的数据已写好。发布标记和连续上界解决的是另外两个问题。

</details>

[上一天](../../Week4/Day2/README.md#d37-复用前的检查) · [目录](../../README.md) · [下一天：消费循环的进度](../../Week4/Day4/README.md#d39-消费循环的进度)
