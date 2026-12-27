# D37 复用前的检查

第 8 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-8-周)

[上一天：从工厂追到格子](../Day1/README.md) · [课程目录](../../README.md) · [下一天：发布缺口](../Day3/README.md)

> **先预测**　容量 4，序号 0～3 已发布，最慢处理器报告到 0。再申请一格和一次申请两格，哪些旧序号必须已经用完？

## 开始前

回看[第 24 天](../../Week5/Day4/README.md)。今天读的是 `SingleProducerSequencer`。可以把它理解为负责发号和防止过早复用的管理员。仍然只有一个生产者。

写好后，从仓库根目录运行 [SingleSequencerLab](SingleSequencerLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week8/Day2/SingleSequencerLab.csproj
```

## 手算申请边界，再到源码核对

容量 4，想申请序号 4。它会占用序号 0 的位置，所以必须确认旧的 0 已被所有需要它的人用完。源码中的 `wrapPoint` 就是本次写入会覆盖的最后一个旧序号。回想 D15，那里 `read` 是下次要读的序号，这里的最小完成进度相当于 `read - 1`。

1. 将自己的 [D24 练习](../../Week5/Day4/README.md)复制到 [Program.cs](Program.cs)，重现暂停窗口。记下将申请的最后一个序号 `hi`、容量 `size`、保护环的最小完成序号 `min`。用 `hi - size > min` 预判不能申请，再用 `TryNext` 验证。第一次申请失败后，在 `try` 内主动 `release.Set()`，限时等进度到 3，再试一次 `TryNext`。任何一次成功都须填好并发布，保留 `finally` 中的放行作为保障。
2. 另在纸上固定 `size = 4`，分别从已申请到 3 的状态开始算 `hi = 4, min = -1` 与 `hi = 4, min = 0`，再算一次拿两格时 `hi = 5, min = 0`。边界相等可以通过。最小进度是“最后已完成”，不是“下一个要读”。
3. 在下面的 `Next` 和 `TryNext` 路径找出什么时候重读最慢进度。缓存旧进度能减少跨线程读取。当缓存不足以证明安全时要重新确认。再定位 `Publish`，把它与第 19 天的游标日志对应起来。

### 源码定位

- [SingleProducerSequencer.cs：Next](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L113-L162) → `NextInternal` → `NextInternalOnWrapPointReached`。圈出 `_nextValue`、`_cachedValue`、`wrapPoint` 与 `current`，对照两个刷新条件和等待循环。
- [TryNextInternal](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L166-L197) → [HasAvailableCapacity](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L85-L110)。找 `DisruptorUtil.GetMinimumSequence` 如何读取 `_gatingSequences`，比较失败分支和成功分支对 `_nextValue` 的影响。
- [Publish](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L219-L234)：对照 `_cursor.SetValue` 与回绕检查里写入**旧位置**的 `SetValueVolatile`。再看 [SequenceGroups.AddSequences](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SequenceGroups.cs#L11-L37) 怎样初始化新注册的进度。

**想一想**　在 D24 暂停窗口中，只有主流程能放行。若它调用 `Next()`，能否在发现没位置时立刻执行拒绝逻辑？换成 `TryNext` 时，失败会不会消耗本次要申请的序号？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　三个纸面判断依次为不能、可以、不能。`hi = 4` 只需旧的 0 已用完，`hi = 5` 还需要旧的 1 已用完。实测暂停时申请失败，放行后可以拿到 4。处理器可能从 -1 直接推进到 3。

**参考思路**　`Next()` 会在内部等位置，无法立即走拒绝分支。`TryNext` 容量不足时返回假，单生产者的 `_nextValue` 不前进。拿不到号时可以直接拒绝或限时重试，但不能调用 `Publish`。

</details>

[上一天：从工厂追到格子](../Day1/README.md) · [课程目录](../../README.md) · [下一天：发布缺口](../Day3/README.md)
