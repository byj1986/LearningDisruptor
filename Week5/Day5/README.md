# D25 给等待设预算

第 5 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-5-周)

[上一天：让环确定地变满](../Day4/README.md) · [课程目录](../../README.md) · [下一天：广播和分工](../../Week6/Day1/README.md)

## 开始前

把 [D24 的练习](../Day4/Program.cs)中已跑通的代码复制到今天的 [Program.cs](Program.cs)，保留原项目作为对照。

从仓库根目录运行 [PublishDeadlineLab](PublishDeadlineLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week5/Day5/PublishDeadlineLab.csproj
```

## 今日实验

昨天满了就拒绝。现在客户愿意等一会儿，但不能没有期限。目标是同一笔最多成功交出一次，而不是每试一次就算一笔新订单。

1. 保留昨天满环的前四笔和 `finally`。将第 5 笔的尝试改为下面的循环。`openAfterMiss` 先设为 `false`，下一轮设为 `true`。这里只用一个生产者，第一次失败后由它决定是否放行。

```csharp
bool openAfterMiss = false, sent = false;
int attempts = 0;
var clock = System.Diagnostics.Stopwatch.StartNew();
while (clock.Elapsed < TimeSpan.FromMilliseconds(500))
{
    attempts++;
    if (ring.TryNext(out long s))
    {
        try { ring[s].Id = 4; ring[s].Amount = 100; }
        finally { ring.Publish(s); }
        sent = true;
        break;
    }
    if (openAfterMiss) release.Set();
    Thread.Sleep(1);
}
Console.WriteLine($"尝试 {attempts} 次，已交出 {sent}");
```

2. 等待预算从首次尝试开始，失败不能重置。这里的 `Sleep(1)` 只让重试慢一点，不用它证明消费已经完成。调度和执行有开销，500 毫秒不是精确返回时间。
3. 两轮都等正常排空后数回调。第二轮若仍拒绝，打印消费进度并适当增加预算，仍须短于消费者保护时限。不要把晚到的成功重记成拒绝。

**本周过关**：持续满环时 5 笔输入、4 笔发布、1 笔拒绝。及时腾位时应看到第 5 笔只发布一次。能解释为什么尝试次数不能加入业务笔数，以及为什么 `BlockingWaitStrategy` 不能替生产者设置这个期限。

**想一想：持续每秒送来 100 笔，只能做完 80 笔，空环多给 200 格大约能撑多久？**

<details>
<summary>先自己回答，再展开</summary>

按匀速、其他条件不变估算，每秒多积 20 笔，只多争取约 10 秒。之后仍要减速、拒绝、扩充处理能力或调整业务要求。

</details>

[上一天：让环确定地变满](../Day4/README.md) · [课程目录](../../README.md) · [下一天：广播和分工](../../Week6/Day1/README.md)
