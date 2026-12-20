# D50 能解释自己的选择

第 10 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-10-周)

[上一天：匀速和突发](../Day4/README.md) · [课程目录](../../README.md) · [回到起点](../../Week1/Day1/README.md)

## 开始前

今天不引入新 API。主要交付物是一份能让别人重复你的实验、理解取舍的短报告。[Program.cs](Program.cs) 可以继续留空，也可以放你自己写的结果核对器。运行本页项目本身不会自动执行其他实验。

从仓库根目录运行 [SelectionReview](SelectionReview.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week10/Day5/SelectionReview.csproj
```

## 今日实验

先写需求，再看结果。假设你在给一个内存订单服务选型：一条订单只需要处理一次，还是审计和计费都要收到？丢一条是否允许？进程重启后要不要恢复？平均吞吐和最慢请求哪个更重要？

1. 选一个具体情景，事先写出完成速率、P99 和 CPU 预算。没有真实需求就标“练习假设”。如果要求断电后找回订单，两种内存结构单独使用都不满足，先指出缺少的持久化与恢复设计。
2. 从根目录复跑一组正常、一组故障和一组性能用例。下列命令启动的是你第 9、10 周写好的项目。必须另记自己使用的参数、故障开关或常量；空入口没有输出不算通过。

```powershell
dotnet run -c Release --project ./Week9/Day3/OrderFailureLab.csproj
dotnet run -c Release --project ./Week9/Day5/PipelineParityLab.csproj
dotnet run -c Release --project ./Week10/Day1/ThroughputBenchmark.csproj
dotnet run -c Release --project ./Week10/Day4/LatencyBurstBenchmark.csproj
```

3. 查[第 45 天](../../Week9/Day5/README.md)的正确性记录和两套负载的原始结果。选一条结论，换一个条件试图推翻它，例如把均匀输入换成同总量突发。发现差异时保留两次原始数字。

### 一页报告模板

- 需求：谁写、谁读、顺序和丢失要求、目标与来源。
- 复现：代码版本、机器、`dotnet --info`、命令、容量、生产者模式、等待策略、预热、样本数与计时起止。
- 正确性：正常和失败输入，预期与实测各是什么？有无拒绝或未完成？
- 证据：两边的完成速率、P99 口径、平均占核、分配、发送迟到及原始记录位置。
- 选择：本场景用什么，增加了哪些维护责任，什么条件下改选？不能判断时还缺哪一组证据？

**结课过关**：合上讲义解释一个槽位从领取到下次复用经过了谁；解释消费者落后时怎么办；指出哪份证据支持你的决定。能说出结论不适用的情况。只完成正常路径时可以交一份有限结论，不要补造性能数字。

**想一想：如果两边都满足目标，是否应该选吞吐量更高的一边？**

<details>
<summary>先自己回答，再展开</summary>

不必。单读者、异步交接且现有通道满足目标时，简单和易维护本身有价值。若多个阶段要共读有序事件，且团队能维护槽位生命周期和故障策略，再结合实测考虑 Disruptor。若缺持久化保障，要先解决那个需求。

</details>

[上一天：匀速和突发](../Day4/README.md) · [课程目录](../../README.md) · [回到起点](../../Week1/Day1/README.md)
