# D04 异步等待

第 1 周 · 第 4 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-1-周)

[上一天：用任务取回结果](../Day3/README.md) · [课程目录](../../README.md) · [下一天：等齐与观察异常](../Day5/README.md)

## 开始前

先运行 [V4 示例](Exercise.Part1.cs)，再将入口中的调用换成下面的小实验。早餐示例在 [Part2](Part2.AsyncAwait.cs)，其他异步场景见 [Part5](Part5.AsyncScenarios.cs)。

从仓库根目录运行 [AsyncAwaitLab](AsyncAwaitLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week1/Day4/AsyncAwaitLab.csproj
```

## 今日实验

`Thread.Sleep` 让当前线程停工。`Task.Delay` 先返回一个计时任务。`await` 遇到尚未完成的任务时，可以暂停当前方法，把控制权交还调用者；方法中依赖结果的后半段以后再继续。已经完成时可以直接往下走。

1. 启用 `await AccumulateCompareV4();`。只看前半段：哪一条日志可以写在启动计时器和等待结束之间？最后那条测试异常留到明天。
2. 改为下面的小实验。这里用一个自己控制完成时机的任务代替计时器。`SetResult` 相当于宣布“现在可以继续”。

```csharp
static async Task Watch(Task ready)
{
    Console.WriteLine("A");
    await ready;
    Console.WriteLine("B");
}
var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
Task watching = Watch(gate.Task);
Console.WriteLine("C");
gate.SetResult();
await watching;
```

3. 只把 `Watch(gate.Task)` 改成 `Watch(Task.CompletedTask)`。先预测再运行。保留 `await watching`，让 `Main` 等工作结束。

**过关**：第一轮 A、C、B；第二轮 A、B、C。若第一轮卡住，检查是否在 `SetResult` 之前就 `await watching`，这样谁还能发通知？

**想一想：异步是不是让 await 后面那行先执行？**

<details>
<summary>先自己回答，再展开</summary>

不是。B 仍要等 `ready` 完成。能先做别的事的是调用方。`async` 允许方法使用 `await`，本身不要求新建线程，也不承诺恢复时更换线程。

</details>

[上一天：用任务取回结果](../Day3/README.md) · [课程目录](../../README.md) · [下一天：等齐与观察异常](../Day5/README.md)
