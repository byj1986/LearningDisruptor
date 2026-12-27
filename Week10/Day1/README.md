# D46 完成吞吐量

第 10 周 · 第 1 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-10-周)

[上一天：先验收再计时](../../Week9/Day5/README.md) · [课程目录](../../README.md) · [下一天：速度的资源成本](../Day2/README.md)

> **先预测**　同一轮 100000 笔，写完用 0.4 秒，最后一笔记账完成用 0.5 秒。哪个时间适合算完成吞吐量？先把两个速率都算一遍。

## 开始前

把[环版本](../../Week9/Day2/README.md)和[通道版本](../../Week9/Day4/README.md)已通过校验的核心移到 [Program.cs](Program.cs)。只保留一份 `Ledger` 与一个入口，用参数或常量一次选一种实现。两个实现都使用 D45 验收过的业务规则。本周所有数字都来自你自己的机器，先保留一份未经处理的原始记录。

写好后，从仓库根目录运行 [ThroughputBenchmark](ThroughputBenchmark.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week10/Day1/ThroughputBenchmark.csproj
```

## 把结束时间交给处理订单的人记录

吞吐量是每秒完成多少笔。发送完毕时最后几笔可能还在排队。两种实现都从第一笔尝试前开始，到最后一笔业务完成为止。初始化和关闭另记。

1. 按照 [D45](../../Week9/Day5/README.md) 的全有效配置，使用 Release、关闭调试器。一写一读、容量 1024、满时等待、逐笔交接。关闭每笔日志和编号列表，保留四项汇总及编号和。先用小样本确认计数没坏。
2. 在每轮启动前创建 `var done = new TaskCompletionSource<long>(TaskCreationOptions.RunContinuationsAsynchronously);`。把它和 `n` 传给 `Sink` 或 Channel 的 `Consume`。读者完成第 `n` 次 `Apply` 后用 `done.TrySetResult(Stopwatch.GetTimestamp())` 交出结束时刻。两边都用同一规则。设置 `n > 0`，空输入只做正确性测试。
3. 文件顶部加 `using System.Diagnostics;`。就绪后、开始计时前声明 `using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(30));`。在第一笔申请或 `WriteAsync` 前记 `long start = Stopwatch.GetTimestamp();`，最后一次发布作用域结束或写入成功后记 `long sent = Stopwatch.GetTimestamp();`。在能访问这两个变量的异步方法中取出结束时间。改造 D42 时可把返回类型换为 `Task<Ledger>` 并加 `async`。保留正常收尾和对账，确认通过再输出结果。

```csharp
long finish = await done.Task.WaitAsync(stop.Token);
double seconds = Stopwatch.GetElapsedTime(start, finish).TotalSeconds;
Console.WriteLine($"完成耗时 {seconds * 1000:F2} ms，完成 {n / seconds:F0} 笔/秒");
Console.WriteLine($"发送耗时 {Stopwatch.GetElapsedTime(start, sent).TotalMilliseconds:F2} ms");
```

4. 正式测试前用另一个实例预热，预热结束后关好并重建实例、清零。Disruptor 保留 `Started` 检查，通道先调用 `Consume()`，两者都在 `start` 之前完成准备。每种至少三轮，交替顺序。把 `n` 放大到每轮约 1～3 秒，双方使用相同 `n`。若无法在相同 `n` 下都落入该范围，保留相同 `n` 并记录实际耗时。

**测量记录**　每轮填一行，预热单独标明，不计入中位数。跨轮不要复用已经完成的 `done`。

| 实现 | 轮次 | 笔数 | 发送耗时 ms | 完成耗时 ms | 完成笔数/秒 | 对账是否通过 |
| --- | --- | ---: | ---: | ---: | ---: | --- |
| | | | | | | |

**别让测量卡在发送阶段**　给整轮设期限。环按 [D25](../../Week5/Day5/README.md) 循环尝试 `TryNext`，每次尝试前调用 `stop.Token.ThrowIfCancellationRequested()`，拿到号后仍须发布。Channel 把停止令牌传给 `WriteAsync`，按 [D13](../../Week3/Day3/README.md) 结束写端并观察读者。等待 `done` 时也传同一令牌或使用剩余期限。超时就停止新增、限时收尾，整轮作废。

**想一想**　假设同一配置三轮分别是 18、19、30 万笔/秒。若只报最快值，读者会漏掉什么？再看自己的原始记录，哪一项能证明这轮确实做完了 `n` 笔？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　例子发送速率是 25 万笔/秒，完成速率是 20 万笔/秒。每轮保留 `n`、发送耗时、完成耗时、完成速率、对账结果。`sent` 由写者采集，末次写入返回后它可能被抢占，因此 `sent` 也可能晚于 `finish`。

**参考思路**　最快值掩盖了另两轮的表现。例子的中位数是 19 万笔/秒，范围是 18～30 万。保留每轮原始数据，结合读者在第 `n` 次 `Apply` 后记录的 `finish` 与最终账本判断。仅凭 `sent` 不能证明业务完成。

</details>

[上一天：先验收再计时](../../Week9/Day5/README.md) · [课程目录](../../README.md) · [下一天：速度的资源成本](../Day2/README.md)
