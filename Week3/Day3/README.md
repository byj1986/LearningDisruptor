# 第 6 周｜两条支路再汇合

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 6 周阅读](../../阅读资料.md#第-6-周)

## 开始前

把[昨天的三阶段程序](../Day2/README.md#d29-找到真正的完成点)复制到 [Program.cs](Program.cs)。先保留原输出作为对照。图里的每个点代表一个处理阶段，每条依赖表示谁需要先看到谁的结果。这种连接方式也叫消费拓扑。

从仓库根目录运行 [DiamondPipelineLab](DiamondPipelineLab.csproj)：

```powershell
dotnet run -c Release --project ./Week3/Day3/DiamondPipelineLab.csproj
```

## D30 哪些事可以并行

第 6 周 · 第 5 天 · 约 90 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-6-周)

昨天的 `Charge` 读取 `Valid`，不能直接与校验并排。先改业务分工：一个人只判断合规，另一个只算“如果有效应该收多少”，最后一人做决定。这就是两条支路汇合的菱形结构。

1. 给事件加 `int Candidate`。把 `Charge` 改为 `Quote`，它只读 `Amount`，只写 `Candidate = Amount / 10`。校验器仍然只读编号、只写 `Valid`。发布前清理两个输出。
2. 在 `Summary` 开头计算 `e.Fee = e.Valid ? e.Candidate : 0;`，其余核算不变。注册改为下面这一行。两个前置都报告了相应进度，汇总才可处理。

```csharp
pipeline.HandleEventsWith(new Check(), new Quote()).Then(summary);
```

3. 运行 20 和 1000 笔，与昨天逐项对比。单独记录编号 10 的候选费用、实际费用。如果不符，检查 `Quote` 有没有读取 `Valid`。
4. 验证依赖：按[第 27 天](../Day1/README.md#d27-最慢的人决定复用)只暂停校验第 0 笔，先发 4 笔。等报价进度到 3，检查汇总仍为 -1。`finally` 放行再排空。交换暂停方复跑是选做。

**本周过关**：结果与串行版一致，编号 10 的候选为 10、实际为 0。能分别给“都要完整副本”“B 要 A 的结果”“C 要 A 和 B 的结果”写出注册语句。这里共享同一事件，“副本”指处理机会，不是自动深拷贝。

**想一想：分成三个处理器一定更快吗？**

<details>
<summary>先自己回答，再展开</summary>

不一定。判断和除法很便宜，跨线程交接本身也花时间。依赖图先回答哪些操作必须有先后；是否值得拆开需要和同样工作量的单处理器对照。

</details>

[上一天](../../Week3/Day2/README.md#d29-找到真正的完成点) · [目录](../../README.md) · [下一天：两个生产者](../../Week3/Day4/README.md#d31-两个生产者)
