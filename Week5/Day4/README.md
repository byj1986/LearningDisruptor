# D24 让环确定地变满

第 5 周 · 第 4 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-5-周)

[上一天：两种批次](../Day3/README.md) · [课程目录](../../README.md) · [下一天：给等待设预算](../Day5/README.md)

## 开始前

把[第 17 天的程序](../../Week4/Day2/README.md)复制到 [Program.cs](Program.cs)，保持容量 4、`Single` 和一个处理器。重看[第 9 天的门](../../Week2/Day4/README.md)。实验有意让消费者停住，务必先写好放行路径。

从仓库根目录运行 [BackpressureLab](BackpressureLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week5/Day4/BackpressureLab.csproj
```

## 今日实验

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

[上一天：两种批次](../Day3/README.md) · [课程目录](../../README.md) · [下一天：给等待设预算](../Day5/README.md)
