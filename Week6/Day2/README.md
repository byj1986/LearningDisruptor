# D27 最慢的人决定复用

第 6 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-6-周)

[上一天：广播和分工](../Day1/README.md) · [课程目录](../../README.md) · [下一天：用依赖保证先后](../Day3/README.md)

## 开始前

把 [D26 的练习](../Day1/Program.cs)中已跑通的代码复制到今天的 [Program.cs](Program.cs)，保留原项目作为对照。

从仓库根目录运行 [SlowConsumerLab](SlowConsumerLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week6/Day2/SlowConsumerLab.csproj
```

## 今日实验

两人共看同一张单，统计看完不代表审计也看完。框架用每个处理器报告的完成序号限制复用，这种保护进度通常叫 **gating sequence**。-1 表示还没完成第 0 笔。

1. 复用[满环实验](../../Week5/Day4/README.md)。容量 4，只有审计处理器在第 0 笔暂停；统计处理器不设门。先发 0～3，主流程等 `entered`，不要调用阻塞式的第 5 次申请。
2. 用下面的语句等待快方追上，记录两方进度。若 `caughtUp` 为假，本轮没有得到想要的观察窗口，先放行再排查。不要直接读还在写入的 `Seen.Count`。

```csharp
bool caughtUp = SpinWait.SpinUntil(
    () => pipeline.GetSequenceValueFor(stats) == 3, TimeSpan.FromSeconds(2));
Console.WriteLine($"审计 {pipeline.GetSequenceValueFor(audit)}，统计 {pipeline.GetSequenceValueFor(stats)}");
```

3. 在这个窗口尝试一次 `ring.TryNext`，成功也必须填写并发布。`finally` 先放行再关机。新起一轮，不暂停审计；等两边都到 3 后再试同一笔。

**过关**：第一轮审计 -1、统计 3，仍然拿不到第 5 格；第二轮拿得到序号 4，两边最终各 5 笔。若快方也停在 -1，检查是否把两人串联了、是否共用了同一扇门。

**想一想：审计只需要三个字段，能异步慢慢处理吗？**

<details>
<summary>先自己回答，再展开</summary>

可以先复制三个字段，再交给另一个有界通道。但要重新回答通道满了怎么办、退出时谁等审计落地、允许丢失吗。提早归还格子不代表审计已经完成。

</details>

[上一天：广播和分工](../Day1/README.md) · [课程目录](../../README.md) · [下一天：用依赖保证先后](../Day3/README.md)
