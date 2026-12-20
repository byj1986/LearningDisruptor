# 第 7 周｜一笔失败后怎么办

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 7 周阅读](../../阅读资料.md#第-7-周)

[D33 正常收工](#d33-正常收工) · [D34 记录失败后继续](#d34-记录失败后继续) · [D35 关闭超时与恢复](#d35-关闭超时与恢复)

## 开始前

在 [Program.cs](Program.cs) 从[单生产者最小程序](../../Week2/Day1/README.md#d17-第一次真正发布)重新开始。容量 8，一个处理器，每轮 6 笔（0～5）。故意让总量小于容量，先隔离满环的影响。各轮独立重建实例和信号。

从仓库根目录运行 [ExceptionShutdownLab](ExceptionShutdownLab.csproj)：

```powershell
dotnet run -c Release --project ./Week3/Day5/ExceptionShutdownLab.csproj
```

## D33 正常收工

第 7 周 · 第 3 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-7-周)

“写完了”“最后一笔处理完了”“处理循环要退出了”是不同的时刻。先跑通没有故障的路径，后面才知道异常打断了哪一步。

1. 处理器新增下面的成员；`OnEvent` 在业务完成后才 `Ok++`。`TaskCompletionSource` 就是[第 4 天](../../Week1/Day1/README.md#d04-异步等待)那张可以手动标为完成的任务。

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

[上一天](../../Week3/Day4/README.md#d32-如何发现重复与丢失) · [目录](../../README.md) · [下一天：记录失败后继续](#d34-记录失败后继续)

## D34 记录失败后继续

第 7 周 · 第 4 天 · 约 90 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-7-周)

第 2 号订单（第三笔）在业务处理中抛错。它不是昨天没发布的订单，也不是业务规则判定的无效订单。今天明确选择“记一次失败，继续后面的订单”，只在没有下游的单处理器中演示。

1. 在 `OnEvent` 的成功累加之前加入 `if (order.Id == 2) throw new FormatException("模拟坏单");`。先准备异常处理器，再运行。保存失败编号的值，不要保存 `order` 引用。
2. 在文件末尾定义 `sealed class Errors : IExceptionHandler<OrderEvent>`，用 IDE 的“实现接口”生成本机版本要求的成员。给类加 `public readonly List<long> Failed = new();`。将**单条事件**的处理成员改成下面的逻辑。启动、关闭、超时、整批等其他异常不要静默吞掉，应记录并作为实验失败上报。

```csharp
public void HandleEventException(Exception ex, long sequence, OrderEvent order)
{
    if (ex is not FormatException) throw new InvalidOperationException("非预期错误", ex);
    Failed.Add(order.Id);
    Console.WriteLine($"序号 {sequence} 失败：{ex.Message}");
}
```

3. 在注册业务处理器之前执行 `var errors = new Errors(); pipeline.SetDefaultExceptionHandler(errors);`。保留昨天的收尾逻辑。运行，检查是否还能处理 3。另跑一次只让最后一笔失败。

**过关**：每轮发布 6、成功 5、失败 1、未完成 0。最后一笔失败时也能收尾。若等待逻辑只在 `Ok == 6` 时才结束，它等的是一个不可能达到的条件。

**想一想：异常处理器正常返回，意味着框架会重试这笔吗？**

<details>
<summary>先自己回答，再展开</summary>

不会。这里处理循环可以推进到后续事件。要重试需另定策略，并考虑重复扣款。多阶段时还要给下游明确的失败标记，不能把推进的序号当作成功。

</details>

[上一天](#d33-正常收工) · [目录](../../README.md) · [下一天：关闭超时与恢复](#d35-关闭超时与恢复)

## D35 关闭超时与恢复

第 7 周 · 第 5 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-7-周)

现在去掉异常注入，只让最后一笔在成功计数前停住。关闭超时先说明“期限内未排空”，不是说处理线程消失了。目标是超时后仍有办法退出。

1. 复用[第 24 天的两扇门](../../Week2/Day5/README.md#d24-让环确定地变满)，暂停条件改成 `sequence == 5`。让保护等待最多 10 秒。发完 6 笔，确认生产已结束、末笔已经进入暂停，再尝试关机。
2. 用下面的代码替换正常路径上原来的一次关机。意外失败路径也要放行，无法正常关闭时调用 `Halt` 并记录失败。不要在任何还可能用到信号的回调退出前销毁它。

```csharp
try
{
    pipeline.Shutdown(TimeSpan.FromMilliseconds(100));
}
catch (TimeoutException)
{
    Console.WriteLine("期限内未排空");
}
finally { release.Set(); }
pipeline.Shutdown(TimeSpan.FromSeconds(5));
await printer.Stopped.Task.WaitAsync(TimeSpan.FromSeconds(2));
```

3. 分开记录暂停时与恢复后的状态。再推演一个不同场景：处理器永久故障，发布者还在重试。让故障方发出停止信号，取消生产重试，已取得的槽位仍须交出；收回生产任务，解除暂停，无法排空则请求停止。不要等一个永远达不到的目标数。

**本周过关**：短时关闭抛出超时，暂停时有 1 笔未完成，放行后成功 6、未完成 0，收到关闭通知。保护等待若先超时，该轮作废。能分别解释正常、继续、超时三种路径。

**想一想：什么时候可以算出最终未完成数量？**

<details>
<summary>先自己回答，再展开</summary>

确认生产与消费都不再修改统计后，按“发布数减成功数减失败数”计算（本例没有业务无效）。若未确认停止，只能写快照，不能宣布最终结果。`Halt` 也不能替业务代码打开门。

</details>

[上一天](#d34-记录失败后继续) · [目录](../../README.md) · [下一天：从工厂追到格子](../../Week4/Day1/README.md#d36-从工厂追到格子)
