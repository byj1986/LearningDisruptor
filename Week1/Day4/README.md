# D04 等待时谁能继续做事

第 1 周 · 第 4 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-1-周)

[上一天：用任务取回结果](../Day3/README.md) · [课程目录](../../README.md) · [下一天：等齐两份结果再出账](../Day5/README.md)

小票要等付款确认后才能打印。收银台能不能在等待时先做另一件事？今天让自己决定通知何时到达，不靠猜测哪条线程会更快。

> **先预测**　打印方法先显示 A，收到确认才显示 B。主流程调用它，拿到返回的任务后显示 C，再发送确认。三个字母会按什么顺序出现？

## 开始前

使用 `static async Task Main()`。今天只研究等待，先把金额计算放在一边。

写好后，从仓库根目录运行 [AsyncAwaitLab](AsyncAwaitLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week1/Day4/AsyncAwaitLab.csproj
```

## 1. 控制付款确认的时机

`TaskCompletionSource` 让你手动完成一个任务。`gate.Task` 交给等待的人，`gate.SetResult()` 表示确认已到。构造参数用于安排等待后的代码如何继续，今天不用展开。

```csharp
static async Task PrintReceipt(Task paid)
{
    Console.WriteLine("A 等待确认");
    await paid;
    Console.WriteLine("B 打印小票");
}

var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
Task printing = PrintReceipt(gate.Task);
Console.WriteLine("C 收银台可以继续");
gate.SetResult();
await printing;
```

运行前把 A、B 写在 `PrintReceipt` 那一列，把 C 和发送确认写在 `Main` 那一列。运行后在两列之间画箭头，标出谁在等谁。

## 2. 让确认提前到达

只把 `gate.SetResult();` 移到 `Task printing = PrintReceipt(gate.Task);` 之前，保留 `await printing;`。两轮的字母顺序有何不同？

调用异步方法时，会先执行到需要暂停的地方。`await` 遇到未完成的任务，当前方法可以暂停并把控制权交还调用者。任务已经完成时，可以直接执行后面的代码。

## 3. 区分阻塞和异步等待

[D02](../Day2/README.md) 的 `Join` 会占住调用线程。`Thread.Sleep(500)` 也会占住当前线程一段时间。`Task.Delay(500)` 则返回一个计时任务，可以先保存它、做点别的事，再 `await` 它。**选做**　把第一轮的 `gate.Task` 换成 `Task.Delay(500)`，去掉创建和完成 `gate` 的语句。解释为什么手动通知更适合验证第一轮的顺序。

**想一想**　回到第一轮。若在打印 C 之后先 `await printing;`，再 `gate.SetResult();`，谁还能发出确认？只画等待关系，不运行这个版本。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　第一轮为 A、C、B，第二轮为 A、B、C。能区分“调用返回了一个任务”和“打印已经完成”。

**参考思路**　第一轮打印方法在 `await paid` 暂停，主流程取回控制权，才有机会显示 C、发出确认。第二轮确认已到，打印方法可以直接执行 B。若主流程先等 `printing`，打印方法又等它发送确认，两方就会互相等待。计时器何时到期受实际经过时间影响，手动信号则能保证在 C 之后才发送。

</details>

[上一天：用任务取回结果](../Day3/README.md) · [课程目录](../../README.md) · [下一天：等齐两份结果再出账](../Day5/README.md)
