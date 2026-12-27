# D09 收到通知再读

第 2 周 · 第 4 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-2-周)

[上一天：原子操作](../Day3/README.md) · [课程目录](../../README.md) · [下一天：先写内容再发布](../Day5/README.md)

> **先预测**　门最初关闭。写者写好金额后调用一次 `Set()`，两名读者先后来到，没人调用 `Reset()`。能通过几人？

## 开始前

使用 `static async Task Main()`。前两课解决谁能修改数据。今天换成一人写订单，两人只读，看看怎样通知读者可以开始了。

写好后，从仓库根目录运行 [SignalLab](SignalLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week2/Day4/SignalLab.csproj
```

## 先写金额，再通知读者

交接一份写好的订单时，读者要知道“现在可以读了”。`ManualResetEventSlim` 像一扇门。初始值 `false` 表示关闭，`Set()` 打开，`Wait` 等它打开。它会保持打开，直到 `Reset()`。这和一次只让一个人进入的锁用途不同。

1. 先在纸上标出哪一句写金额、哪一句发通知、哪一句读金额。再把这段放进 `Main`。

```csharp
using var ready = new ManualResetEventSlim(false);
int amount = 0;
Task writer = Task.Run(() => { amount = 100; ready.Set(); });
if (ready.Wait(TimeSpan.FromSeconds(2)))
    Console.WriteLine(amount);
else
    Console.WriteLine("未收到通知");
await writer;
Console.WriteLine(ready.Wait(0));
```

2. 在启动任务前也打印一次 `ready.Wait(0)`，它只检查、不等待。再跑一轮，删掉 `ready.Set()`，保留超时分支。最后恢复它。
3. 恢复 `Set()` 后，先 `await writer;`，再让两名读者各调用一次 `ready.Wait(0)`，为真才打印金额。这样可以稳定测试晚到的读者。`using var` 会在方法退出时释放信号，若改用两个任务，退出前记得等齐。

**想一想**　写者连续调用两次 `ready.Set()`，读者随后只调用一次 `ready.Wait(0)`。能根据它的返回值判断写者共交了几笔订单吗？把它和只调用一次 `Set()` 的结果对比。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　原片段在期限内收到通知时打印 100、`True`。加了启动前的检查才会多出一个 `False`。漏通知时打印“未收到通知”，最后仍为 `False`。一次 `Set()` 后不关门，两个读者都能读到 100。

**参考思路**　两次实验都返回 `True`。信号记录门是否打开，晚到的读者也能通过，但连续开门不会累计订单数。要逐笔保留数据，可用 [D11 的队列](../../Week3/Day1/README.md)。

</details>

[上一天：原子操作](../Day3/README.md) · [课程目录](../../README.md) · [下一天：先写内容再发布](../Day5/README.md)
