# 从第一条线程到 Disruptor

**[从第 1 天开始：只算 1 + 2 + 3 + 4](Week1/Day1/README.md)** · [学习方法与订单规则](Disrupt学习计划.md) · [按周查资料](阅读资料.md)

假设你会写简单的 C# 循环、方法和类，没学过线程、并发或 Disruptor。先把计算交给另一个人，接着让两个人共享一份账本，最后让一笔订单经过校验、计费和汇总。每次先用几笔能手算的数据检验自己的理解。

Disruptor 是一个让同一进程里的生产者和处理器通过环形缓冲区交接事件的库。它适合解决某些高频、有序的交接问题。课程也会用 .NET 自带的 Channel 做同样的工作，看看什么时候没必要引入它。

## 怎么安排时间

每周 5 个学习日，共 **10 周、50 天**。前几天约 45～60 分钟，后面的实现与测量约 75～90 分钟。按各日估算共 59 小时，含手写、运行和自测，不含额外查资料或排查环境。每周另留一个机动时段，不安排第六课。遇到卡点就把后面的课顺延。

- 第 1～3 周从零学并发。第 4 周第 2 天有[首个完整的 Disruptor 程序](Week4/Day2/README.md)。
- 学完第 7 周，可以独立实现并验证一条小型内存流水线。第 8～10 周进一步读源码、做项目和验证选型。
- **一天一个项目**。`Week1/Day1` 到 `Week10/Day5` 与下方课表一一对应。每个目录都有当天的 `README.md`、`Program.cs` 和独立的 `.csproj`。例如 D17 在 `Week4/Day2`。

## 第一次运行

安装 [.NET 10 SDK](https://dotnet.microsoft.com/zh-cn/download/dotnet/10.0) 或能构建 `net10.0` 的更新 SDK，确认有 .NET 10 运行时。可以打开 [LearningDisruptor.sln](LearningDisruptor.sln)。下列命令和所有讲义里的项目命令都从仓库根目录执行。

1. 打开 [Program.cs](Week1/Day1/Program.cs)，默认入口计算 `AccumulateCore(1, 4)`，无需先修改文件。
2. 运行下面的命令，最后应看到 `10`。第一次只需要第一个项目，不必先配完全部依赖。

```powershell
dotnet --list-sdks
dotnet --list-runtimes
dotnet run -c Release --project ./Week1/Day1/ConcurrencyLab.csproj
```

后面的空项目要按讲义自己写，构建通过并不表示练习已完成。第 4 周起使用 NuGet 的 `Disruptor 6.0.1`，首次还原需要可用包源。代码块标注为完整程序时，只替换对应的空入口；局部片段按位置加入，不要覆盖已有练习。

## 每日课表

### 第 1 周：一段工作什么时候结束

从手算 1 到 4 的和开始。能用同步调用、线程和任务得到相同结果，解释异常从哪里传回来。本周约 5 小时。

- [D01 同步调用](Week1/Day1/README.md) · 45 分钟 · [ConcurrencyLab](Week1/Day1/ConcurrencyLab.csproj)
- [D02 启动与汇合](Week1/Day2/README.md) · 60 分钟 · [ThreadJoinLab](Week1/Day2/ThreadJoinLab.csproj)
- [D03 用任务取回结果](Week1/Day3/README.md) · 60 分钟 · [TaskResultLab](Week1/Day3/TaskResultLab.csproj)
- [D04 异步等待](Week1/Day4/README.md) · 60 分钟 · [AsyncAwaitLab](Week1/Day4/AsyncAwaitLab.csproj)
- [D05 等齐与观察异常](Week1/Day5/README.md) · 75 分钟 · [WhenAllLab](Week1/Day5/WhenAllLab.csproj)

### 第 2 周：两个人同时改一份数据

亲手制造一次丢更新，再决定何时需要锁、原子操作或通知。本周约 5 小时 30 分钟。

- [D06 丢掉的一次加法](Week2/Day1/README.md) · 60 分钟 · [RaceConditionLab](Week2/Day1/RaceConditionLab.csproj)
- [D07 锁住完整的一步](Week2/Day2/README.md) · 75 分钟 · [SharedStateLab](Week2/Day2/SharedStateLab.csproj)
- [D08 原子操作](Week2/Day3/README.md) · 60 分钟 · [AtomicOperationsLab](Week2/Day3/AtomicOperationsLab.csproj)
- [D09 收到通知再读](Week2/Day4/README.md) · 60 分钟 · [SignalLab](Week2/Day4/SignalLab.csproj)
- [D10 先写内容再发布](Week2/Day5/README.md) · 75 分钟 · [VisibilityLab](Week2/Day5/VisibilityLab.csproj)

### 第 3 周：用有限的空间接力

用 Channel 体验满、空、结束和取消，再用四格数组解释安全复用。本周约 5 小时 15 分钟。

- [D11 第一条队列](Week3/Day1/README.md) · 60 分钟 · [ChannelLab](Week3/Day1/ChannelLab.csproj)
- [D12 满了就等](Week3/Day2/README.md) · 75 分钟 · [ChannelBackpressureLab](Week3/Day2/ChannelBackpressureLab.csproj)
- [D13 取消与正常完成](Week3/Day3/README.md) · 60 分钟 · [ChannelCancellationLab](Week3/Day3/ChannelCancellationLab.csproj)
- [D14 序号与下标](Week3/Day4/README.md) · 45 分钟 · [RingIndexLab](Week3/Day4/RingIndexLab.csproj)
- [D15 空满与安全复用](Week3/Day5/README.md) · 75 分钟 · [RingBufferLab](Week3/Day5/RingBufferLab.csproj)

### 第 4 周：第一条 Disruptor 流水线

先亲自调用处理器，再让框架接手。能发一笔、收一笔、正常停止，并处置写到一半的订单。本周约 5 小时 30 分钟。

- [D16 先手动处理一笔](Week4/Day1/README.md) · 45 分钟 · [OrderEventLab](Week4/Day1/OrderEventLab.csproj)
- [D17 第一次真正发布](Week4/Day2/README.md) · 75 分钟 · [OrderPipeline](Week4/Day2/OrderPipeline.csproj)
- [D18 怎样知道全部处理完](Week4/Day3/README.md) · 75 分钟 · [ConsumptionCheckLab](Week4/Day3/ConsumptionCheckLab.csproj)
- [D19 申请不等于发布](Week4/Day4/README.md) · 60 分钟 · [PublishProtocolLab](Week4/Day4/PublishProtocolLab.csproj)
- [D20 填到一半出错](Week4/Day5/README.md) · 75 分钟 · [FillFailureLab](Week4/Day5/FillFailureLab.csproj)

### 第 5 周：复用、批量与背压

观察同一对象怎样换成下一笔订单。让环真正填满，为下一笔选择拒绝或等待。本周约 5 小时 45 分钟。

- [D21 找到回绕的那一格](Week5/Day1/README.md) · 60 分钟 · [SequenceWrapLab](Week5/Day1/SequenceWrapLab.csproj)
- [D22 保留值还是保留引用](Week5/Day2/README.md) · 60 分钟 · [EventSnapshotLab](Week5/Day2/EventSnapshotLab.csproj)
- [D23 两种批次](Week5/Day3/README.md) · 75 分钟 · [BatchingLab](Week5/Day3/BatchingLab.csproj)
- [D24 让环确定地变满](Week5/Day4/README.md) · 75 分钟 · [BackpressureLab](Week5/Day4/BackpressureLab.csproj)
- [D25 给等待设预算](Week5/Day5/README.md) · 75 分钟 · [PublishDeadlineLab](Week5/Day5/PublishDeadlineLab.csproj)

### 第 6 周：谁要等谁

让审计和计费读同一笔，再试串行和分支汇合。用实际结果验证依赖。本周约 6 小时 15 分钟。

- [D26 广播和分工](Week6/Day1/README.md) · 60 分钟 · [MulticastLab](Week6/Day1/MulticastLab.csproj)
- [D27 最慢的人决定复用](Week6/Day2/README.md) · 75 分钟 · [SlowConsumerLab](Week6/Day2/SlowConsumerLab.csproj)
- [D28 用依赖保证先后](Week6/Day3/README.md) · 75 分钟 · [SerialPipelineLab](Week6/Day3/SerialPipelineLab.csproj)
- [D29 找到真正的完成点](Week6/Day4/README.md) · 75 分钟 · [PipelineSummaryLab](Week6/Day4/PipelineSummaryLab.csproj)
- [D30 哪些事可以并行](Week6/Day5/README.md) · 90 分钟 · [DiamondPipelineLab](Week6/Day5/DiamondPipelineLab.csproj)

### 第 7 周：多个入口与异常收尾

用业务编号发现重复和漏单。分别演练正常结束、失败后继续、关机超时后恢复。本周约 6 小时 15 分钟。

- [D31 两个生产者](Week7/Day1/README.md) · 75 分钟 · [MultiProducerLab](Week7/Day1/MultiProducerLab.csproj)
- [D32 如何发现重复与丢失](Week7/Day2/README.md) · 75 分钟 · [DeliveryCheckLab](Week7/Day2/DeliveryCheckLab.csproj)
- [D33 正常收工](Week7/Day3/README.md) · 60 分钟 · [ShutdownLab](Week7/Day3/ShutdownLab.csproj)
- [D34 记录失败后继续](Week7/Day4/README.md) · 90 分钟 · [HandlerFailureLab](Week7/Day4/HandlerFailureLab.csproj)
- [D35 关闭超时与恢复](Week7/Day5/README.md) · 75 分钟 · [ExceptionShutdownLab](Week7/Day5/ExceptionShutdownLab.csproj)

### 第 8 周：读懂五处关键源码

从已经见过的现象反查 6.0.1 的具体方法。每次只追一条路径，不要求通读框架。本周约 6 小时。

- [D36 从工厂追到格子](Week8/Day1/README.md) · 60 分钟 · [RingBufferInternalsLab](Week8/Day1/RingBufferInternalsLab.csproj)
- [D37 复用前的检查](Week8/Day2/README.md) · 75 分钟 · [SingleSequencerLab](Week8/Day2/SingleSequencerLab.csproj)
- [D38 发布缺口](Week8/Day3/README.md) · 75 分钟 · [MultiSequencerLab](Week8/Day3/MultiSequencerLab.csproj)
- [D39 消费循环的进度](Week8/Day4/README.md) · 75 分钟 · [EventProcessorLab](Week8/Day4/EventProcessorLab.csproj)
- [D40 等待策略和处理器时间](Week8/Day5/README.md) · 75 分钟 · [WaitStrategyLab](Week8/Day5/WaitStrategyLab.csproj)

### 第 9 周：让两种实现算出同一本账

先写单线程参考版，再做单处理器 Disruptor 和单读者 Channel，用同一组正常与失败输入验收。本周约 6 小时 30 分钟。

- [D41 先有标准答案](Week9/Day1/README.md) · 60 分钟 · [ReferenceLedgerLab](Week9/Day1/ReferenceLedgerLab.csproj)
- [D42 合成单处理器版本](Week9/Day2/README.md) · 90 分钟 · [FullOrderPipeline](Week9/Day2/FullOrderPipeline.csproj)
- [D43 把失败也算进结果](Week9/Day3/README.md) · 75 分钟 · [OrderFailureLab](Week9/Day3/OrderFailureLab.csproj)
- [D44 一写一读的对照组](Week9/Day4/README.md) · 90 分钟 · [ChannelPipeline](Week9/Day4/ChannelPipeline.csproj)
- [D45 先验收再计时](Week9/Day5/README.md) · 75 分钟 · [PipelineParityLab](Week9/Day5/PipelineParityLab.csproj)

### 第 10 周：用数据做选择

比较完成速度、资源和尾延迟。交一份能复现的选择理由，允许结论是证据不足。本周约 7 小时。

- [D46 完成吞吐量](Week10/Day1/README.md) · 90 分钟 · [ThroughputBenchmark](Week10/Day1/ThroughputBenchmark.csproj)
- [D47 速度的资源成本](Week10/Day2/README.md) · 75 分钟 · [ResourceBenchmark](Week10/Day2/ResourceBenchmark.csproj)
- [D48 从单笔到尾延迟](Week10/Day3/README.md) · 90 分钟 · [LatencyBenchmark](Week10/Day3/LatencyBenchmark.csproj)
- [D49 匀速和突发](Week10/Day4/README.md) · 90 分钟 · [LatencyBurstBenchmark](Week10/Day4/LatencyBurstBenchmark.csproj)
- [D50 能解释自己的选择](Week10/Day5/README.md) · 75 分钟 · [SelectionReview](Week10/Day5/SelectionReview.csproj)
