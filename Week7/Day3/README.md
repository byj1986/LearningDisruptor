# D33 正常收工

第 7 周 · 第 3 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-7-周)

[上一天：如何发现重复与丢失](../Day2/README.md) · [课程目录](../../README.md) · [下一天：记录失败后继续](../Day4/README.md)

## 开始前

在 [Program.cs](Program.cs) 从[单生产者最小程序](../../Week4/Day2/README.md)重新开始。容量 8，一个处理器，每轮 6 笔（0～5）。故意让总量小于容量，先隔离满环的影响。各轮独立重建实例和信号。

从仓库根目录运行 [ShutdownLab](ShutdownLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week7/Day3/ShutdownLab.csproj
```

## 今日实验

“写完了”“最后一笔处理完了”“处理循环要退出了”是不同的时刻。先跑通没有故障的路径，后面才知道异常打断了哪一步。

1. 处理器新增下面的成员；`OnEvent` 在业务完成后才 `Ok++`。`TaskCompletionSource` 就是[第 4 天](../../Week1/Day4/README.md)那张可以手动标为完成的任务。

```csharp
public int Ok;
public readonly TaskCompletionSource Stopped =
    new(TaskCreationOptions.RunContinuationsAsynchronously);
public void OnStart() => Console.WriteLine("处理器启动");
public void OnShutdown() => Stopped.TrySetResult();
```

2. 保存 `printer` 实例。生产循环在每个发布作用域**结束后**累计发布数，退出循环后不再接受新单。仍用 `pipeline.Shutdown(TimeSpan.FromSeconds(5));` 排空。发生超时则 `Halt()`，本轮失败。
3. 关闭后执行 `await printer.Stopped.Task.WaitAsync(TimeSpan.FromSeconds(2));`，再读 `Ok`。分别试空输入与 6 笔。不要在回调中调用等待自己完成的 `Shutdown`。

**过关**：两组都能收到关闭通知，正常时发布数等于成功数。空输入也能退出，说明没有依靠最后一笔触发关闭。`OnShutdown` 证明进入收尾回调，不表示工作线程已经返回。

**想一想：为什么不直接 await pipeline.Start()？**

<details>
<summary>先自己回答，再展开</summary>

这里的 `Start` 返回写入用的 `RingBuffer<T>`，并不是消费者任务。需要观察业务完成或生命周期时，使用相应的进度或通知。

</details>

[上一天：如何发现重复与丢失](../Day2/README.md) · [课程目录](../../README.md) · [下一天：记录失败后继续](../Day4/README.md)
