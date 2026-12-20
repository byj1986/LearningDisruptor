# D46 完成吞吐量

第 10 周 · 第 1 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-10-周)

[上一天：先验收再计时](../../Week9/Day5/README.md) · [课程目录](../../README.md) · [下一天：速度的资源成本](../Day2/README.md)

## 开始前

把[环版本](../../Week9/Day2/README.md)和[通道版本](../../Week9/Day4/README.md)已通过校验的核心移到 [Program.cs](Program.cs)。只保留一份 `Ledger` 与一个入口，用参数或常量一次选一种实现。先不追求通用测量框架。

从仓库根目录运行 [ThroughputBenchmark](ThroughputBenchmark.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week10/Day1/ThroughputBenchmark.csproj
```

## 今日实验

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

[上一天：先验收再计时](../../Week9/Day5/README.md) · [课程目录](../../README.md) · [下一天：速度的资源成本](../Day2/README.md)
