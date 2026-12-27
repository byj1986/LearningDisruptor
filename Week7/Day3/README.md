# D33 正常收工

第 7 周 · 第 3 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-7-周)

[上一天：如何发现重复与丢失](../Day2/README.md) · [课程目录](../../README.md) · [下一天：记录失败后继续](../Day4/README.md)

> **先预测**　只启动处理器，发布 0 笔就正常关机。`OnStart`、`OnEvent`、`OnShutdown` 各应调用几次？再写出 6 笔时的次数。

## 开始前

在 [Program.cs](Program.cs) 从[单生产者最小程序](../../Week4/Day2/README.md)重新开始。容量 8，一个处理器，每轮 6 笔（0～5）。故意让总量小于容量，先隔离满环的影响。各轮独立重建实例和信号。

写好后，从仓库根目录运行 [ShutdownLab](ShutdownLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week7/Day3/ShutdownLab.csproj
```

## 分别观察启动、处理和停止

“写完了”“最后一笔处理完了”“处理循环要退出了”是不同的时刻。先画一条时间线，标出写者最后一次发布、最后一次 `Ok++` 和 `OnShutdown`。空输入时哪些动作不存在，哪些动作仍然应该发生？

1. 保留 D17 的 `Started`、`OnStart` 和启动检查，给 `Printer` 增加下面的成员。`OnEvent` 在业务完成后才 `Ok++`。`TaskCompletionSource` 就是[第 4 天](../../Week1/Day4/README.md)那张可以手动标为完成的任务。

```csharp
public int Ok;
public readonly TaskCompletionSource Stopped =
    new(TaskCreationOptions.RunContinuationsAsynchronously);
public void OnShutdown() => Stopped.TrySetResult();
```

2. 沿用 [D18 的循环](../../Week4/Day3/README.md)，但把 `using var slot = …;` 换成 D17 的 `using (...) { ... }`。循环前声明 `int published = 0;`，在循环内、发布块的右花括号**之后**执行 `published++`，确保计数时已经发布。仍用 `pipeline.Shutdown(TimeSpan.FromSeconds(5));` 排空。发生超时则 `Halt()`，本轮失败。
3. 关闭后执行 `await printer.Stopped.Task.WaitAsync(TimeSpan.FromSeconds(2));`，再读 `Ok`。分别试空输入与 6 笔。不要在回调中调用等待自己完成的 `Shutdown`。

**想一想**　想知道“处理器已启动”“6 笔业务已成功”“已进入收尾回调”这三件事，分别检查哪个信号或计数？`pipeline.Start()` 的返回值能用来 `await` 这三件事吗？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　空输入的三个回调次数为 1、0、1，六笔时为 1、6、1。两轮都收到关闭通知，发布数与成功数一致。若空输入卡住，检查是不是把通知写在了最后一笔的 `OnEvent` 中。

**参考思路**　`Start()` 返回写入用的 `RingBuffer<OrderEvent>`。就绪看 `Started.Task`，业务成功看不再变化的 `Ok` 与发布数，进入收尾看 `Stopped.Task`。收到关闭通知后仍要对账。通知只证明进入了收尾回调，不能证明工作线程已经返回。

</details>

[上一天：如何发现重复与丢失](../Day2/README.md) · [课程目录](../../README.md) · [下一天：记录失败后继续](../Day4/README.md)
