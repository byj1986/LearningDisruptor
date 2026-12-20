# 第 10 周｜多少工作真正做完了

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 10 周阅读](../../阅读资料.md#第-10-周)

[D46 完成吞吐量](#d46-完成吞吐量) · [D47 速度的资源成本](#d47-速度的资源成本)

## 开始前

把[环版本](../Day1/README.md#d42-合成单处理器版本)和[通道版本](../Day2/README.md#d44-一写一读的对照组)已通过校验的核心移到 [Program.cs](Program.cs)。只保留一份 `Ledger` 与一个入口，用参数或常量一次选一种实现。先不追求通用测量框架。

从仓库根目录运行 [ThroughputBenchmark](ThroughputBenchmark.csproj)：

```powershell
dotnet run -c Release --project ./Week5/Day3/ThroughputBenchmark.csproj
```

## D46 完成吞吐量

第 10 周 · 第 1 天 · 约 90 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-10-周)

吞吐量是每秒完成多少笔。发送完毕时最后几笔可能还在排队。两个程序都要从第一笔尝试前开始，到最后一笔业务完成为止。初始化和关闭另记。

1. 用第 45 天的全有效配置。一写一读、容量 1024、满时等待、逐笔交接。关闭每笔日志和编号列表，保留四项汇总及编号和。先用小样本确认计数没坏。
2. 在启动前创建 `TaskCompletionSource<long>`，使用 `RunContinuationsAsynchronously`。读者完成第 `n` 次 `Apply` 后用 `TrySetResult(Stopwatch.GetTimestamp())` 交出结束时刻。两边都用同一规则。设置 `n > 0`，空输入只做正确性测试。
3. 文件顶部加 `using System.Diagnostics;`。在第一笔申请或 `WriteAsync` 前记 `long start = Stopwatch.GetTimestamp();`，最后一次发布或写入返回后记 `sent`。主控限时取结束值，按下列片段计算。完整收尾和对账成功后才采信这一轮。

```csharp
long finish = await done.Task.WaitAsync(TimeSpan.FromSeconds(30));
double seconds = Stopwatch.GetElapsedTime(start, finish).TotalSeconds;
Console.WriteLine($"完成 {n / seconds:F0} 笔/秒");
Console.WriteLine($"发送耗时 {Stopwatch.GetElapsedTime(start, sent).TotalMilliseconds:F2} ms");
```

4. 正式测试前用另一个实例预热，关好后重新建实例、清零，确保两边读者都已就绪。每种至少三轮，交替顺序。把 `n` 放大到每轮约 1～3 秒，双方使用相同 `n`。超时要沿用前面的取消、停止和收尾办法，不能只给最后一次等待加超时。

**过关**：保存配置、每轮笔数、两个耗时、吞吐量和核对结果。手算校验：100000 笔用 0.5 秒是每秒 200000 笔。`sent` 在写者侧采集，最后一次返回后可能被抢占，不强求它比消费者时间戳小。

**想一想：为什么不用一轮最快值作结论？**

<details>
<summary>先自己回答，再展开</summary>

最快值可能只是调度、预热或后台负载碰巧有利。保存原始轮次，排序后先看中间值和波动，再决定差异是否稳定。

</details>

[上一天](../../Week5/Day2/README.md#d45-先验收再计时) · [目录](../../README.md) · [下一天：速度的资源成本](#d47-速度的资源成本)

## D47 速度的资源成本

第 10 周 · 第 2 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-10-周)

同样每秒做完十万笔，一个程序用半颗核，另一个用两颗核，运行成本就不同。今天用进程范围的读数，避免漏掉后台处理器。把资源采样做成单独一组，避免干扰昨天的主测量。

1. 用 `System.Diagnostics.Process.GetCurrentProcess()` 保存 `process`。程序和采样方法都预热后，在第一笔前和主控观察到末笔完成后各取一次快照，不把打印和关机算进去。两次采用相同顺序。

```csharp
process.Refresh();
TimeSpan cpu = process.TotalProcessorTime;
long bytes = GC.GetTotalAllocatedBytes(precise: true);
int gen0 = GC.CollectionCount(0);
long stamp = Stopwatch.GetTimestamp();
```

2. 用两次字节差除以 `n` 得每笔分配，用 CPU 秒差除以两次 `stamp` 之间的实际秒数得平均占核。`gen0` 差是第 0 代回收次数，既不是字节数也不是暂停时间。资源窗口含通知和采样开销，单独注明。
3. 两个实现分别测至少三轮。然后只对其中一个实现临时打开逐笔字符串构造并保留可观察的用途，比较分配是否变化。这个扰动实验不能混入主结果。

**过关**：至少能从一对原始读数复算每笔字节与平均占核。例如 2 秒内进程用了 3 个 CPU 秒，平均占 1.5 核。若差异小于各自波动，就写“目前看不出稳定差异”。

**想一想：为什么不用 `GC.GetAllocatedBytesForCurrentThread()`？**

<details>
<summary>先自己回答，再展开</summary>

当前线程可能只是发布者，实际工作还在其他线程，异步方法也可能换线程。进程范围仍会包含无关分配，所以每次只运行一种实现，别把每个字节都归给库。

</details>

[上一天](#d46-完成吞吐量) · [目录](../../README.md) · [下一天：从单笔到尾延迟](../../Week5/Day4/README.md#d48-从单笔到尾延迟)
