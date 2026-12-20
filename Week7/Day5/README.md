# D35 关闭超时与恢复

第 7 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-7-周)

[上一天：记录失败后继续](../Day4/README.md) · [课程目录](../../README.md) · [下一天：从工厂追到格子](../../Week8/Day1/README.md)

## 开始前

从 [D33 的正常关闭版本](../Day3/README.md) 起步，保持容量 8、6 笔订单和一个处理器。不要开启 D34 的故障注入。

从仓库根目录运行 [ExceptionShutdownLab](ExceptionShutdownLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week7/Day5/ExceptionShutdownLab.csproj
```

## 今日实验

现在去掉异常注入，只让最后一笔在成功计数前停住。关闭超时先说明“期限内未排空”，不是说处理线程消失了。目标是超时后仍有办法退出。

1. 复用[第 24 天的两扇门](../../Week5/Day4/README.md)，暂停条件改成 `sequence == 5`。让保护等待最多 10 秒。发完 6 笔，确认生产已结束、末笔已经进入暂停，再尝试关机。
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

[上一天：记录失败后继续](../Day4/README.md) · [课程目录](../../README.md) · [下一天：从工厂追到格子](../../Week8/Day1/README.md)
