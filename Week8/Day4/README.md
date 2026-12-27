# D39 消费循环的进度

第 8 周 · 第 4 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-8-周)

[上一天：发布缺口](../Day3/README.md) · [课程目录](../../README.md) · [下一天：等待策略和处理器时间](../Day5/README.md)

> **先预测**　假设一批可读范围为 0～2，回调已经成功处理了 0 和 1，还在处理 2。批次开始前对外进度是 -1，此时外面一定能读到 1 吗？

## 开始前

从[第 34 天的失败实验](../../Week7/Day4/README.md)出发。把处理器、异常策略和入口复制到 [Program.cs](Program.cs)。保留两个运行条件。正常轮注释掉抛错语句，失败轮只让编号 2 抛错。用同一组 0～5 核对两轮日志。

写好后，从仓库根目录运行 [EventProcessorLab](EventProcessorLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week8/Day4/EventProcessorLab.csproj
```

## 跟踪一次回调和一次异常

`OnEvent` 是你写的业务方法。框架还有一个循环在等待可读范围、取对象、调用你的方法、报告进度。两者不能混为一谈。`SequenceBarrier` 是读者询问“从我需要的位置起，能读到哪里”的地方。

1. 从 `EventProcessorFactory.Create` 按参数类型找入口。我们实现的是 `IEventHandler<T>`，对应 `EventProcessor`。不要因为方法里有 `endOfBatch` 就跳进 `BatchEventProcessor`，后者用于整批接口。
2. 在 `ProcessEvents` 找 `WaitFor`、索引取值、`OnEvent` 和 `SetValue`。假设本批可读 0～2，逐个写出回调参数与哪一次 `endOfBatch` 为真。实际批次可能因调度不同而变化。
3. 给正常与序号 2 抛错的两轮各画一条路径，路径上标出“业务回调 → 异常处理（若有）→ 进度更新 → 下一个序号”。跟到异常处理器返回后的进度更新，找出为什么下一次能处理 3。对照 [D35 的门](../../Week7/Day5/README.md) 读 `Halt` 的取消路径，找出谁能结束处理器自己写的 `release.Wait(...)`。

### 源码定位

- [EventProcessorFactory.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessorFactory.cs)：比较 `Create<T>` 的最后一个参数和 `typeof`。`IEventHandler<T>` 对应 `EventProcessor<T,…>`；[BatchEventProcessor.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/BatchEventProcessor.cs) 服务于 `IBatchEventHandler<T>.OnBatch`，确认后返回主线。
- [EventProcessor.cs：ProcessEvents](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessor.cs#L129-L172)：依次找 `_sequenceBarrier.WaitFor`、`_batchSizeLimiter.ApplyMaxBatchSize`、`_dataProvider[nextSequence]`、`_eventHandler.OnEvent`。对比两个 `_sequence.SetValue` 与 `HandleEventException` 的先后。
- [Halt 与 Run](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessor.cs#L61-L122) → [SequenceBarrier.CancelProcessing](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SequenceBarrier.cs)：找 `_runState`、取消令牌和唤醒，再回看循环里的取消过滤条件与 `Run` 的 `finally`。

**想一想**　沿着序号 2 抛出 `FormatException` 的路径读代码。若 `HandleEventException` 记下失败后正常返回，下一次从哪个序号继续？处理完 0～5 时，为什么进度、成功数和失败数可能分别是 5、5、1？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　纸面批次的 `(sequence, endOfBatch)` 是 `(0, false)`、`(1, false)`、`(2, true)`。在源码里能指出正常批尾、异常返回后的两处进度更新。`Halt` 取消框架等待，不能替你调用业务门的 `release.Set()`。

**参考思路**　普通处理循环通常在批尾报告进度，因此处理 2 时外面仍可能读到 -1。异常处理器正常返回后，循环会标记已处理到 2，接着处理 3。0～5 共六笔，末序号是 5，五笔成功、一笔失败，三者并不冲突。

</details>

[上一天：发布缺口](../Day3/README.md) · [课程目录](../../README.md) · [下一天：等待策略和处理器时间](../Day5/README.md)
