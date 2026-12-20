# 第 8 周｜源码走读五：没事时线程在干什么

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 8 周阅读](../../阅读资料.md#第-8-周)

## 开始前

在 [Program.cs](Program.cs) 复用[最小程序](../../Week2/Day1/README.md#d17-第一次真正发布)，只改等待策略。这里测试的是消费者等消息，不是生产者等空位。默认先用 `BlockingWaitStrategy`，不用调整线程优先级。

从仓库根目录运行 [WaitStrategyLab](WaitStrategyLab.csproj)：

```powershell
dotnet run -c Release --project ./Week4/Day5/WaitStrategyLab.csproj
```

## D40 等待策略和处理器时间

第 8 周 · 第 5 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-8-周)

等门铃可以坐着等通知，也可以一直看门口。前者通常更省 CPU，后者可能更快发现变化，但会占用运行机会。今天只测空闲代价，不凭它断言延迟高低。

1. 一个处理器，先发一笔，限时等 `GetSequenceValueFor(printer) == 0`。在停止发布但尚未关机的窗口运行下面片段。计时结束再发第二笔，确认还能收到，然后正常关闭。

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

2. 分别换成 `BlockingWaitStrategy`、`YieldingWaitStrategy`。空闲机器上可选做短时 `BusySpinWaitStrategy`；忙等可能占满一颗逻辑核心，资源紧张就跳过。每轮用新进程，Release、无调试器。
3. 回到源码找 `Monitor.Wait`、让出线程和持续检查条件的分支。阻塞策略等待生产者与等待前置处理器可能走不同路径。主线程此处的 `Sleep` 只用来留采样窗口。

### 源码定位

- [BlockingWaitStrategy.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/BlockingWaitStrategy.cs)：追 `WaitFor` 的 `Monitor.Wait(_gate)`，再回到依赖组 `AggressiveSpinWaitFor` → `AggressiveSpinWaitForImpl`，看它何时调用 [AggressiveSpinWait.SpinOnce](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/AggressiveSpinWait.cs)。
- [YieldingWaitStrategy.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/YieldingWaitStrategy.cs) 的 `_spinTries`、`ApplyWaitMethod` 与 [BusySpinWaitStrategy.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/BusySpinWaitStrategy.cs) 的 `WaitFor` 并排读。最后沿 `SequenceBarrier.CancelProcessing` 查三者的 `SignalAllWhenBlocking` 和取消检查。

**本周过关**：留下两组实际经过时间、进程 CPU 时间和两笔完成记录。能用自己的话解释预分配、回绕保护、发布缺口、回调进度、空闲等待各解决什么问题。看不懂优化细节不影响进入下一周。

**想一想：一秒内的进程 CPU 时间为什么可能大于一秒？**

<details>
<summary>先自己回答，再展开</summary>

进程 CPU 时间会累加多个线程在各个核心上的用时。它除以实际经过时间，可近似得到这段时间平均占用的核心数，不是整机 CPU 百分比。

</details>

[上一天](../../Week4/Day4/README.md#d39-消费循环的进度) · [目录](../../README.md) · [下一天：先有标准答案](../../Week5/Day1/README.md#d41-先有标准答案)
