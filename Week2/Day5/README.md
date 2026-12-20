# 第 5 周｜当生产者追上消费者

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 5 周阅读](../../阅读资料.md#第-5-周)

[D24 让环确定地变满](#d24-让环确定地变满) · [D25 给等待设预算](#d25-给等待设预算)

## 开始前

把[第 17 天的程序](../Day1/README.md#d17-第一次真正发布)复制到 [Program.cs](Program.cs)，保持容量 4、`Single` 和一个处理器。重看[第 9 天的门](../../Week1/Day3/README.md#d09-收到通知再读)。实验有意让消费者停住，务必先写好放行路径。

从仓库根目录运行 [BackpressureLab](BackpressureLab.csproj)：

```powershell
dotnet run -c Release --project ./Week2/Day5/BackpressureLab.csproj
```

## D24 让环确定地变满

第 5 周 · 第 4 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-5-周)

第 0 笔正在处理，生产者能不能把同一格借给第 4 笔？今天用两扇门固定现场，一扇告诉主流程“我进来了”，另一扇让主流程决定“现在可以继续”。

1. 将处理器声明改成 `sealed class Printer(ManualResetEventSlim entered, ManualResetEventSlim release) : IEventHandler<OrderEvent>`。在 `OnEvent` 开头加下面一段，`Expired` 是处理器新增的 `public bool Expired;`。

```csharp
if (sequence == 0)
{
    entered.Set();
    if (!release.Wait(TimeSpan.FromSeconds(10))) Expired = true;
}
```

2. 注册前分别 `new ManualResetEventSlim(false)` 创建 `entered` 和 `release`，传入 `var printer = new Printer(entered, release);`，注册这个实例。正常关闭并确认无人再用后才释放信号。
3. 将生产端的 `try` 内容换成下面的片段。**在外层 `finally` 的第一行写 `release.Set();`，然后才执行原来的限时关闭**。主流程不能用会一直等空位的 `Next()` 申请第 5 笔，否则没人开门。

```csharp
for (int i = 0; i < 4; i++)
{
    using var slot = ring.PublishEvent();
    slot.Event().Id = i;
    slot.Event().Amount = 100;
}
if (!entered.Wait(TimeSpan.FromSeconds(3))) throw new TimeoutException();
Console.WriteLine($"已发布 {ring.Cursor}，已完成 {pipeline.GetSequenceValueFor(printer)}");
if (ring.TryNext(out long s))
{
    try { ring[s].Id = 4; ring[s].Amount = 100; }
    finally { ring.Publish(s); }
    Console.WriteLine("意外拿到号，检查暂停是否超时");
}
else Console.WriteLine("第 5 笔没有空位");
```

**过关**：暂停窗口内游标 3、处理进度 -1（还没完成第一笔）、尝试失败。放行后收齐 4 笔，`Expired` 必须为假。若调试断点耗尽了 10 秒，整轮重做。

**想一想：改成更大的环就能去掉放行逻辑吗？**

<details>
<summary>先自己回答，再展开</summary>

不能。消费者还停在第一笔，扩大容量只会推迟第一次失败。`TryNext` 失败时没取得号，不能读写该槽位或调用发布。

</details>

[上一天](../../Week2/Day4/README.md#d23-两种批次) · [目录](../../README.md) · [下一天：给等待设预算](#d25-给等待设预算)

## D25 给等待设预算

第 5 周 · 第 5 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-5-周)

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

[上一天](#d24-让环确定地变满) · [目录](../../README.md) · [下一天：广播和分工](../../Week3/Day1/README.md#d26-广播和分工)
