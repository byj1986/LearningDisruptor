# LearningDisruptor

用 C# 和 .NET 10 做 25 天实验，从“为什么等完四个任务，计数仍然偏小”开始，最后用自己测到的吞吐量、延迟和 CPU 成本，解释何时选择 Disruptor，何时用 Channel 更合适。

**[开始第 1 天](Week1/Day1/README.md)** · [学习总纲与订单规则](Disrupt学习计划.md) · [阅读资料与复习笔记](阅读资料.md) · [结课报告要求](Week5/Day5/README.md)

## 五周分别解决什么问题

- [第 1 周](Week1/Day1/README.md)：工作何时结束，数据何时能读？从独立求和走到共享更新、发布通知、有界队列和单线程环形数组。
- [第 2 周](Week2/Day1/README.md)：槽位何时能复用？跟踪一笔订单的申请、填充、发布、消费，以及满环或填充失败时的处理。
- [第 3 周](Week3/Day1/README.md)：谁必须等谁？用同一批订单验证广播、串行和菱形依赖，再处理多生产者、异常与关闭。
- [第 4 周](Week4/Day1/README.md)：这些现象由哪段源码保证？把前几周的实验记录对应到 Disruptor 6.0.1 的具体方法、字段和分支。
- [第 5 周](Week5/Day1/README.md)：怎样做公平对照？让两个实现先算出相同结果，再测完成吞吐量、分配、发送滞后和尾延迟。

## 开始使用

会写 C# 方法、类、循环、接口和泛型即可开始。准备 .NET 10 SDK 与 `net10.0` 运行时；首次还原需访问 NuGet 包源。可用 IDE 打开 [LearningDisruptor.sln](LearningDisruptor.sln)，也可以在仓库根目录运行：

```powershell
dotnet --list-sdks
dotnet restore ./LearningDisruptor.sln
dotnet build ./LearningDisruptor.sln -c Release
dotnet run -c Release --project ./Week1/Day1/ConcurrencyLab.csproj
```

**运行没有输出？** 先看当天 `Program.cs` 调用了哪个练习。第 1 天已有多组示例，当前调用的 `AccumulateCompareV5()` 是空的复盘入口；要先看线程实验，可在 [Exercise 区域](Week1/Day1/Program.cs) 切换为 `AccumulateCompareV2()`。第 2 天默认运行 `WaitHandleSample()`，共享计数实验需要另写。后续项目从空入口开始，构建成功不代表实验通过。

每一天都有独立项目。第 1～24 天的命令从当天目录执行，第 25 天为方便复现，统一从仓库根目录执行。跨天引用的是已经学过的做法，项目之间不会自动共享你的实现。

第 1 周和 `ChannelPipeline` 只用 .NET 自带库，其余项目引用 `Disruptor 6.0.1`。Wiki 讲解思路，接口与实现以[对应提交](https://github.com/disruptor-net/Disruptor-net/tree/912e2334d91e336209dfb34b26b7d0a24d30a6ae)为准。

## 一份讲义怎么用

1. **先预测。** 看问题、入口和核心概念，记下两道导读题的初步判断，再按表花约 20 分钟定向阅读。无需先读完整本书。
2. **手写并对照。** 按六个时段推进。每次只改一个条件，先跑最小样本，再造出边界情形。120 分钟是预算，可拆成两次；先跑通最小实验，记录下一步再休息。
3. **留下证据。** 在当天“验证与记录”填自己的预测、实测或异常。验收标准不是实测数据。日志较长可另存，写明命令、入口、配置和结果位置。超时或未做就如实标记。
4. **合上资料自测。** 独立答完三题再展开参考答案。答错时回到对应实验，改变一个条件复测。先通过核心验收，再做选做或进入下一天。

## 每日导航

`WeekM/DayN` 中的 `DayN` 每周从 1 重新计数。“全程日”在五周内连续编号，点击每日目录打开对应讲义。

| 全程日 | 每日目录 | 主题 | 项目 |
| --- | --- | --- | --- |
| 1 | [Week1/Day1](Week1/Day1/README.md) | 线程、Task 与异步 | [ConcurrencyLab](Week1/Day1/ConcurrencyLab.csproj) |
| 2 | [Week1/Day2](Week1/Day2/README.md) | 共享状态与原子操作 | [SharedStateLab](Week1/Day2/SharedStateLab.csproj) |
| 3 | [Week1/Day3](Week1/Day3/README.md) | 内存可见性与线程协作 | [VisibilityLab](Week1/Day3/VisibilityLab.csproj) |
| 4 | [Week1/Day4](Week1/Day4/README.md) | 有界队列、背压与取消 | [ChannelLab](Week1/Day4/ChannelLab.csproj) |
| 5 | [Week1/Day5](Week1/Day5/README.md) | 环形缓冲区与基础测量 | [RingBufferLab](Week1/Day5/RingBufferLab.csproj); [ChannelLab](Week1/Day4/ChannelLab.csproj) |
| 6 | [Week2/Day1](Week2/Day1/README.md) | Disruptor 最小示例 | [OrderPipeline](Week2/Day1/OrderPipeline.csproj) |
| 7 | [Week2/Day2](Week2/Day2/README.md) | 申请、填写、发布 | [PublishProtocolLab](Week2/Day2/PublishProtocolLab.csproj) |
| 8 | [Week2/Day3](Week2/Day3/README.md) | 序号、回绕与对象复用 | [SequenceWrapLab](Week2/Day3/SequenceWrapLab.csproj) |
| 9 | [Week2/Day4](Week2/Day4/README.md) | 批量发布与消费批次 | [BatchingLab](Week2/Day4/BatchingLab.csproj) |
| 10 | [Week2/Day5](Week2/Day5/README.md) | 缓冲区满与背压 | [BackpressureLab](Week2/Day5/BackpressureLab.csproj) |
| 11 | [Week3/Day1](Week3/Day1/README.md) | 广播消费 | [MulticastLab](Week3/Day1/MulticastLab.csproj) |
| 12 | [Week3/Day2](Week3/Day2/README.md) | 串行处理流水线 | [SerialPipelineLab](Week3/Day2/SerialPipelineLab.csproj) |
| 13 | [Week3/Day3](Week3/Day3/README.md) | 菱形依赖 | [DiamondPipelineLab](Week3/Day3/DiamondPipelineLab.csproj) |
| 14 | [Week3/Day4](Week3/Day4/README.md) | 多生产者 | [MultiProducerLab](Week3/Day4/MultiProducerLab.csproj) |
| 15 | [Week3/Day5](Week3/Day5/README.md) | 异常策略与正常关闭 | [ExceptionShutdownLab](Week3/Day5/ExceptionShutdownLab.csproj) |
| 16 | [Week4/Day1](Week4/Day1/README.md) | RingBuffer 与 Sequence 源码 | [RingBufferInternalsLab](Week4/Day1/RingBufferInternalsLab.csproj) |
| 17 | [Week4/Day2](Week4/Day2/README.md) | 单生产者序号协调 | [SingleSequencerLab](Week4/Day2/SingleSequencerLab.csproj) |
| 18 | [Week4/Day3](Week4/Day3/README.md) | 多生产者序号协调 | [MultiSequencerLab](Week4/Day3/MultiSequencerLab.csproj) |
| 19 | [Week4/Day4](Week4/Day4/README.md) | 消费者处理循环 | [EventProcessorLab](Week4/Day4/EventProcessorLab.csproj) |
| 20 | [Week4/Day5](Week4/Day5/README.md) | 等待策略 | [WaitStrategyLab](Week4/Day5/WaitStrategyLab.csproj) |
| 21 | [Week5/Day1](Week5/Day1/README.md) | 整理完整订单项目 | [FullOrderPipeline](Week5/Day1/FullOrderPipeline.csproj) |
| 22 | [Week5/Day2](Week5/Day2/README.md) | Channel 对照实现 | [ChannelPipeline](Week5/Day2/ChannelPipeline.csproj) |
| 23 | [Week5/Day3](Week5/Day3/README.md) | 吞吐量与分配测量 | [ThroughputBenchmark](Week5/Day3/ThroughputBenchmark.csproj) |
| 24 | [Week5/Day4](Week5/Day4/README.md) | 延迟、容量与突发流量 | [LatencyBurstBenchmark](Week5/Day4/LatencyBurstBenchmark.csproj) |
| 25 | [Week5/Day5](Week5/Day5/README.md) | 复盘与选型报告 | [SelectionReview](Week5/Day5/SelectionReview.csproj) |
