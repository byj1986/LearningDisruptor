# D09 收到通知再读

第 2 周 · 第 4 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-2-周)

[上一天：原子操作](../Day3/README.md) · [课程目录](../../README.md) · [下一天：先写内容再发布](../Day5/README.md)

## 开始前

在 `Main` 中用下面的代码替换 `await Task.CompletedTask;`。保留 `WaitHandleSample()` 的注释，完成当天实验后再选读 [WaitHandle 示例](MutexFundamentals.cs)。

从仓库根目录运行 [SignalLab](SignalLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week2/Day4/SignalLab.csproj
```

## 今日实验

交接一份写好的订单时，读者要知道“现在可以读了”。`ManualResetEventSlim` 像一扇门：`false` 表示关闭，`Set()` 打开，`Wait` 等它打开。它会保持打开，直到 `Reset()`。这和一次只让一个人进入的锁用途不同。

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
3. 在正常轮加第二个等待读者，先把两个任务都保存好，等它们都退出再释放信号。不要在第一个读者通过时立即关门。

**过关**：正常轮从 `False` 到读出 100，最后仍为 `True`；漏通知轮进入超时分支。`using` 会在作用域结束时释放资源，因此不要让后台任务在退出后继续使用它。

**想一想：如果写者在读者开始等之前就 Set 了呢？**

<details>
<summary>先自己回答，再展开</summary>

门会保持打开，后来的读者也能通过。连续 `Set` 两次却不会储存两笔订单。需要每笔都保留时，应该用队列。

</details>

[上一天：原子操作](../Day3/README.md) · [课程目录](../../README.md) · [下一天：先写内容再发布](../Day5/README.md)
