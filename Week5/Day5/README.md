# D25 给等待设预算

第 5 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-5-周)

[上一天：让环确定地变满](../Day4/README.md) · [课程目录](../../README.md) · [下一天：广播和分工](../../Week6/Day1/README.md)

> **先预测**　容量 4，处理器暂停在第一笔，第五笔首次申请失败。若一直暂停到 500 毫秒预算耗尽，能发布几笔？若首次失败后放行并及时腾出空位呢？

## 开始前

先重现 [D24](../Day4/README.md) 的暂停窗口，确认前四笔都已发布。只替换最后的 `if (ring.TryNext(...))` 和它的 `else`，不要移动等待 `entered` 的位置。

写好后，从仓库根目录运行 [PublishDeadlineLab](PublishDeadlineLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week5/Day5/PublishDeadlineLab.csproj
```

## 给重试设置同一个截止时间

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

2. 每轮给编号 4 单独记三列“尝试次数、成功发布次数、处理器收到次数”。等待预算从首次尝试开始，失败不能重置。这里的 `Sleep(1)` 只让重试慢一点，不用它证明消费已经完成。调度和执行有开销，500 毫秒不是精确返回时间。
3. 两轮都等正常排空后数回调。第二轮若仍拒绝，在 `finally` 放行前打印消费进度并适当增加预算，仍须短于消费者保护时限。若最后一次申请在期限内开始却稍晚成功，仍要填写和发布，不能重记成拒绝。

**想一想**　一笔订单重试了 30 次才拿到号，这笔应计为几次业务输入、几次成功发布？再算一下，若每秒到达 100 笔、处理 80 笔，额外 200 个空位大约能多撑多久？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　持续满环时输入 5、发布 4、拒绝 1。及时腾位时输入 5、发布 5、拒绝 0，编号 4 只出现一次。两轮都要排空，并确认 `Expired` 为假。`BlockingWaitStrategy` 管消费者等数据，生产者等待空位的期限由重试循环控制。

**参考思路**　同一编号反复尝试只算 1 笔输入，成功后退出循环，只发布 1 次。积压每秒增加 20 笔，多 200 格约多支撑 10 秒。持续超载仍需减速、拒绝或提高处理能力。

</details>

## 本周独立题

**给第五笔一次重试机会**　用[五笔小票](../../Disrupt学习计划.md#五笔小票)和容量 4 的环。暂停首笔，分别跑持续满环和及时放行两轮。每轮打印收到的编号、已处理金额、编号 14 的申请次数和成功发布次数。确认重试没有覆盖第一笔的历史。

卡住时回看[D22 的快照](../Day2/README.md)和 [D24 的暂停窗口](../Day4/README.md)。

<details>
<summary>独立题作答后再核对</summary>

持续满环时只收到 10～13，合计 500 分，14 发布 0 次。及时腾位且重试成功时收到 10～14，合计 600 分，14 只发布 1 次。历史中保留的是编号和金额的值。两轮都要检查保护等待没有超时。

</details>

[上一天：让环确定地变满](../Day4/README.md) · [课程目录](../../README.md) · [下一天：广播和分工](../../Week6/Day1/README.md)
