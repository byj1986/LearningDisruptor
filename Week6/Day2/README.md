# D27 最慢的人决定复用

第 6 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-6-周)

[上一天：广播和分工](../Day1/README.md) · [课程目录](../../README.md) · [下一天：用依赖保证先后](../Day3/README.md)

> **先预测**　容量 4，统计已完成到 3，审计还停在序号 0 的回调中。主流程现在申请序号 4，哪一方的进度会限制它？

## 开始前

将自己的 [D26 练习](../Day1/README.md)复制到今天的 [Program.cs](Program.cs)，保留并列注册和两个列表，移除 Channel 对照。

写好后，从仓库根目录运行 [SlowConsumerLab](SlowConsumerLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week6/Day2/SlowConsumerLab.csproj
```

## 只暂停审计，观察两边进度

两人共看同一张单，统计看完不代表审计也看完。框架用每个处理器报告的完成序号限制复用，这种保护进度通常叫 **gating sequence**。-1 表示还没报告完成第一笔（序号 0）。

1. 复用[满环实验](../../Week5/Day4/README.md)。容量 4，从 `Printer` 复制出带 `entered`、`release` 的 `Audit` 类，保留两人的就绪检查，只在序号 0 暂停。统计沿用原 `Printer`。先发 0～3，主流程限时 3 秒等 `entered`，不要调用阻塞式的第 5 次申请。
2. 用下面的语句等待快方追上，记录两方进度。若 `caughtUp` 为假，本轮没有得到想要的观察窗口，先放行再排查。不要直接读还在写入的 `Seen.Count`。

```csharp
bool caughtUp = SpinWait.SpinUntil(
    () => pipeline.GetSequenceValueFor(stats) == 3, TimeSpan.FromSeconds(2));
Console.WriteLine($"审计 {pipeline.GetSequenceValueFor(audit)}，统计 {pipeline.GetSequenceValueFor(stats)}");
```

3. 先写下两个进度中较小的那个数，算出它允许写者复用哪一格。在这个窗口尝试一次 `ring.TryNext`，成功也必须填写并发布。`finally` 先放行再关机。新起一轮，不暂停审计，也跳过等待 `entered`。将上面的限时判断改成两边进度都为 3，满足后再试同一笔。两轮都检查保护等待没有超时。

**想一想**　如果审计只需要 `Id`、`Amount`，能否在回调中复制这两个值，交给另一个有界通道，再返回？若通道已满或程序正在关闭，分别要解决什么问题？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　第一轮审计 -1、统计 3，申请序号 4 失败，放行后各处理 4 笔。第二轮两边都到 3 后可申请序号 4，最终各 5 笔。序号 4 复用第 0 格，容量仍是 4。

**参考思路**　可以先复制值，但通道满时必须决定是等、拒绝还是另作处理。关机时还要停止新增并等待审计端结束。原回调返回只能说明已完成这一步交接，不能据此声称审计已落地。

</details>

[上一天：广播和分工](../Day1/README.md) · [课程目录](../../README.md) · [下一天：用依赖保证先后](../Day3/README.md)
