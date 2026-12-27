# D24 让环确定地变满

第 5 周 · 第 4 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-5-周)

[上一天：两种批次](../Day3/README.md) · [课程目录](../../README.md) · [下一天：给等待设预算](../Day5/README.md)

> **先预测**　容量 4，已发布序号 0～3，处理器被暂停在序号 0 的回调里。生产者能申请到序号 4 吗？写下你预期的游标和消费进度。

## 开始前

把[第 17 天的程序](../../Week4/Day2/README.md)复制到 [Program.cs](Program.cs)，保持容量 4、`Single` 和一个处理器。重看[第 9 天的门](../../Week2/Day4/README.md)。实验有意让消费者停住，务必先写好放行路径。

写好后，从仓库根目录运行 [BackpressureLab](BackpressureLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week5/Day4/BackpressureLab.csproj
```

## 用两次通知固定暂停窗口

第一笔（序号 0）还在处理，生产者能不能把同一格借给第五笔（序号 4）？今天用两扇门固定现场，一扇告诉主流程“我进来了”，另一扇让主流程决定“现在可以继续”。

1. 将处理器声明改成 `sealed class Printer(ManualResetEventSlim entered, ManualResetEventSlim release) : IEventHandler<OrderEvent>`。在 `OnEvent` 开头加下面一段，`Expired` 是处理器新增的 `public bool Expired;`。

```csharp
if (sequence == 0)
{
    entered.Set();
    if (!release.Wait(TimeSpan.FromSeconds(10))) Expired = true;
}
```

2. 两个通知的方向相反。`entered` 由回调发给主流程，`release` 由主流程发给回调。在创建 `printer` 前分别 `new ManualResetEventSlim(false)` 创建 `entered` 和 `release`，将原来的 `new Printer()` 改为 `new Printer(entered, release)`。注册和 `Started` 检查保持不变。保留订单日志，或者按 D18 记录编号。正常排空后检查 `printer.Expired`，确认两个信号都无人再用才释放。
3. 将生产端的 `try` 内容换成下面的片段。**在外层 `finally` 的第一行写 `release.Set();`，然后才执行原来的限时关闭**。主流程不能用会一直等空位的 `Next()` 申请第 5 笔，否则没人开门。

```csharp
for (int i = 0; i < 4; i++)
{
    using var slot = ring.PublishEvent();
    slot.Event().Id = i;
    slot.Event().Amount = 100;
}
if (!entered.Wait(TimeSpan.FromSeconds(3))) throw new TimeoutException();
Console.WriteLine($"发布游标 {ring.Cursor}，消费进度 {pipeline.GetSequenceValueFor(printer)}");
if (ring.TryNext(out long s))
{
    try { ring[s].Id = 4; ring[s].Amount = 100; }
    finally { ring.Publish(s); }
    Console.WriteLine("意外拿到号，检查暂停是否超时");
}
else Console.WriteLine("第 5 笔没有空位");
```

**想一想**　如果把申请第 5 笔的 `TryNext` 换成会等待空位的 `Next()`，而 `release.Set()` 只在主流程的 `finally` 中，这两方各在等什么？代码中的 10 秒保护会怎样影响观察？只作推演。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　在 `entered` 已收到、`release` 未打开、`Expired` 最终为假时，游标为 3、消费进度为 -1、申请失败。放行并正常排空后收齐 0～3。调试断点若耗尽保护时间，整轮重做。

**参考思路**　主流程等消费者交还第 0 格，消费者等主流程放行。没有保护期限，两方就会一直等。这里消费者可能等到 10 秒后自行继续，此时 `Expired` 为真，实验失效。`TryNext` 返回假时没有取得序号，不能写入或发布。

</details>

[上一天：两种批次](../Day3/README.md) · [课程目录](../../README.md) · [下一天：给等待设预算](../Day5/README.md)
