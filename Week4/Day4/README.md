# 第 8 周｜源码走读四：回调是谁调用的

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 8 周阅读](../../阅读资料.md#第-8-周)

## 开始前

从[第 34 天的失败实验](../../Week3/Day5/README.md#d34-记录失败后继续)出发。把处理器、异常策略和入口复制到 [Program.cs](Program.cs)。这次不添加新功能，只解释先前的日志。

从仓库根目录运行 [EventProcessorLab](EventProcessorLab.csproj)：

```powershell
dotnet run -c Release --project ./Week4/Day4/EventProcessorLab.csproj
```

## D39 消费循环的进度

第 8 周 · 第 4 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-8-周)

`OnEvent` 是你写的业务方法。框架还有一个循环在等待可读范围、取对象、调用你的方法、报告进度。两者不能混为一谈。`SequenceBarrier` 是读者询问“从我需要的位置起，能读到哪里”的地方。

1. 从 `EventProcessorFactory.Create` 按参数类型找入口。我们实现的是 `IEventHandler<T>`，对应 `EventProcessor`。不要因为方法里有 `endOfBatch` 就跳进 `BatchEventProcessor`，后者用于整批接口。
2. 在 `ProcessEvents` 找 `WaitFor`、索引取值、`OnEvent` 和 `SetValue`。假设本批可读 0～2，逐个写出回调参数与哪一次 `endOfBatch` 为真。实际批次可能因调度不同而变化。
3. 对比正常与序号 2 抛错的两轮。跟到异常处理器返回后的进度更新，找出为什么下一次能处理 3。观察 `Halt` 的取消路径，检查它能否让你写的 `release.Wait()` 自行返回。

### 源码定位

- [EventProcessorFactory.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessorFactory.cs)：比较 `Create<T>` 的最后一个参数和 `typeof`。`IEventHandler<T>` 对应 `EventProcessor<T,…>`；[BatchEventProcessor.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/BatchEventProcessor.cs) 服务于 `IBatchEventHandler<T>.OnBatch`，确认后返回主线。
- [EventProcessor.cs：ProcessEvents](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessor.cs#L129-L172)：依次找 `_sequenceBarrier.WaitFor`、`_batchSizeLimiter.ApplyMaxBatchSize`、`_dataProvider[nextSequence]`、`_eventHandler.OnEvent`。对比两个 `_sequence.SetValue` 与 `HandleEventException` 的先后。
- [Halt 与 Run](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessor.cs#L61-L122) → [SequenceBarrier.CancelProcessing](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SequenceBarrier.cs)：找 `_runState`、取消令牌和唤醒，再回看循环里的取消过滤条件与 `Run` 的 `finally`。

**过关**：能指出正常批尾与异常返回后的两处进度更新。能解释“进度 5、成功 5、失败 1”完全可以同时成立。找不到调用点时，先核对正在读哪个处理器类。

**想一想：为什么处理器内部已经处理了两笔，外部读到的进度仍可能是 -1？**

<details>
<summary>先自己回答，再展开</summary>

普通处理循环可以等这一批完成后再统一报告进度。处理器内部的工作、对外公布的进度、成功的业务笔数是三种不同的观察。

</details>

[上一天](../../Week4/Day3/README.md#d38-发布缺口) · [目录](../../README.md) · [下一天：等待策略和处理器时间](../../Week4/Day5/README.md#d40-等待策略和处理器时间)
