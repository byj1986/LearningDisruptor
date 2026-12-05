# LearningDisruptor

5周、25个学习日。所有练习代码由你手写，空入口仅用于确保项目可构建。

每日说明采用120分钟实验单元，可拆成两次60分钟。每个README都有6段执行步骤、3组验证场景、排错提示、验收问题及空白实验表；预期结果与实际记录分开填写。先完成核心验收再做选做，源码阅读固定对照Disruptor 6.0.1对应提交。

核心阅读已改用免费官方文章；原书章节对照、全部25天阅读范围和自写复习笔记见[阅读资料.md](阅读资料.md)，每天README提供直接链接。

## 开始使用

1. 在Visual Studio中打开LearningDisruptor.sln，或在本目录运行以下命令。
2. 每天打开对应WeekM/DayN/README.md，在本目录对应的项目里手写练习代码。
3. 每天均已准备好独立的 `csproj` 与空 `Program.cs`；Day编号在每周重置为1～5，全程日号另行标注。

```powershell
dotnet restore ./LearningDisruptor.sln
dotnet build ./LearningDisruptor.sln -c Release
dotnet run --project ./Week1/Day1/ConcurrencyLab.csproj
```

所有空项目目标框架均为 `net10.0`，使用本机已安装的 .NET 10+ SDK 构建（当前仓库未配置 `global.json`）。Week2～Week4 及 Week5/Day1、Day3～Day5 项目已声明 `Disruptor 6.0.1`，其余项目（Week1 与 `ChannelPipeline`）仅依赖 .NET 自带库。首次还原需要访问 nuget.org。

全局总纲、项目安排与关键版本备忘见[Disrupt学习计划.md](Disrupt学习计划.md)；每日120分钟细化步骤、验证场景与验收表统一以各 `WeekM/DayN/README.md` 为单一事实源。本目录中没有预先完成的事件模型、处理器、同步练习或性能实验。

## 每日导航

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
