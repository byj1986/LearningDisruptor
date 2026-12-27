# D40 等待策略和处理器时间

第 8 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-8-周)

[上一天：消费循环的进度](../Day4/README.md) · [课程目录](../../README.md) · [下一天：先有标准答案](../../Week9/Day1/README.md)

> **先预测**　各处理一笔后暂停发送一秒。一轮让消费者阻塞等通知，另一轮让它反复检查并让出执行机会。主线程都在睡眠，两轮的进程 CPU 时间会一样吗？写下你的猜测和理由。

## 开始前

在 [Program.cs](Program.cs) 复用 [D17](../../Week4/Day2/README.md)，保留 `printer` 和就绪检查。先加测量窗口，之后只改等待策略。这里测试的是消费者等消息，不是生产者等空位。默认先用 `BlockingWaitStrategy`，不用调整线程优先级。

写好后，从仓库根目录运行 [WaitStrategyLab](WaitStrategyLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week8/Day5/WaitStrategyLab.csproj
```

## 比较一秒无输入时的资源消耗

等门铃可以坐着等通知，也可以一直看门口。前者通常更省 CPU，后者可能更快发现变化，但会占用运行机会。今天只测空闲代价，不凭它断言延迟高低。

1. 只用一个处理器。启动后先发一笔，退出发布用的 `using` 后，用 [D27 的 `SpinUntil`](../../Week6/Day2/README.md) 限时等 `pipeline.GetSequenceValueFor(printer) == 0`，超时则放弃本轮。在停止发布但尚未关机的窗口运行下面片段。把测量放在外层 `try` 中。计时结束后用另一个短 `using` 发第二笔，限时等进度达到 1，然后正常关闭。

```csharp
using var process = System.Diagnostics.Process.GetCurrentProcess();
var before = process.TotalProcessorTime;
var wall = System.Diagnostics.Stopwatch.StartNew();
Thread.Sleep(1000);
wall.Stop();
process.Refresh();
var cpu = process.TotalProcessorTime - before;
Console.WriteLine($"经过 {wall.Elapsed.TotalMilliseconds:F0} ms，进程 CPU {cpu.TotalMilliseconds:F0} ms");
```

2. 分别换成 `BlockingWaitStrategy`、`YieldingWaitStrategy`。空闲机器上可选做短时 `BusySpinWaitStrategy`。忙等可能占满一颗逻辑核心，资源紧张就跳过。每轮用新进程，Release、无调试器。
3. 回到源码找 `Monitor.Wait`、让出线程和持续检查条件的分支。阻塞策略等待生产者与等待前置处理器可能走不同路径。主线程此处的 `Sleep` 只用来留采样窗口。记录自己实际运行过的策略，填入下表。

| 策略 | 实际经过 ms | 进程 CPU ms | 平均占核 | 两笔都完成了吗 | 空闲时主要在做什么 |
| --- | ---: | ---: | ---: | --- | --- |
| Blocking | | | | | |
| Yielding | | | | | |

### 源码定位

- [BlockingWaitStrategy.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/BlockingWaitStrategy.cs)：追 `WaitFor` 的 `Monitor.Wait(_gate)`，再回到依赖组 `AggressiveSpinWaitFor` → `AggressiveSpinWaitForImpl`，看它何时调用 [AggressiveSpinWait.SpinOnce](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/AggressiveSpinWait.cs)。
- [YieldingWaitStrategy.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/YieldingWaitStrategy.cs) 的 `_spinTries`、`ApplyWaitMethod` 与 [BusySpinWaitStrategy.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/BusySpinWaitStrategy.cs) 的 `WaitFor` 并排读。最后沿 `SequenceBarrier.CancelProcessing` 查三者的 `SignalAllWhenBlocking` 和取消检查。

**想一想**　假设经过 1000 ms，进程 CPU 时间增加了 1400 ms。这个结果可能吗？它相当于平均占用几颗逻辑核心？能否据此判定哪种策略处理订单更快？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　两组都要有第一笔、第二笔的完成记录和实测的经过时间、进程 CPU 时间、平均占核。读数不必符合预想，若相差很小，记录机器负载并重测。

**参考思路**　多个线程可以同时在不同核心上运行，累计 CPU 时间能超过实际经过时间。`1400 / 1000 = 1.4`，平均约占 1.4 个逻辑核心。这里测的是空闲等待成本，无法判断有负载时的处理速度或尾延迟。

</details>

## 本周独立题

**为什么编号 15 还读不到**　纸上追踪一个多生产者环。容量 4，序号 0～3 均已处理。A 预留序号 4（订单 14）尚未发布，B 已发布序号 5（订单 15）。标出两个下标、游标和从 4 开始的连续可读上界。A 补发后哪些值改变？用两个源码方法解释。

卡住时回看[D36 的索引](../Day1/README.md)和 [D38 的发布缺口](../Day3/README.md)。

<details>
<summary>独立题作答后再核对</summary>

下标分别为 0、1。游标已到 5，连续上界只有 3。A 补发后上界变成 5，游标仍为 5。`IsAvailable` 判断指定格在这一圈是否发布，`GetHighestPublishedSequence` 从需求起点检查连续区间。用序号 0 上一圈的标记不能证明 4 已经就绪。

</details>

[上一天：消费循环的进度](../Day4/README.md) · [课程目录](../../README.md) · [下一天：先有标准答案](../../Week9/Day1/README.md)
