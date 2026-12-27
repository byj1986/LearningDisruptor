# D47 速度的资源成本

第 10 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-10-周)

[上一天：完成吞吐量](../Day1/README.md) · [课程目录](../../README.md) · [下一天：从单笔到尾延迟](../Day3/README.md)

> **先预测**　一轮处理 100000 笔，分配增加 3200000 字节，实际经过 2 秒，进程累计用了 3 个 CPU 秒。先算每笔字节和平均占核。

## 开始前

把自己的 [D46 练习](../Day1/README.md)复制到今天的 [Program.cs](Program.cs)，保留相同的配置和完成通知。把 D46 的耗时输出移到两次采样之后。今天要保留原始读数，明天合上程序也能复算。

写好后，从仓库根目录运行 [ResourceBenchmark](ResourceBenchmark.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week10/Day2/ResourceBenchmark.csproj
```

## 两次采样，计算差值

同样每秒做完十万笔，一个程序用半颗核，另一个用两颗核，运行成本就不同。今天用进程范围的读数，避免漏掉后台处理器。把资源采样做成单独一组，避免干扰昨天的主测量。

1. 在测量方法中用 `using var process = Process.GetCurrentProcess();`，保留 `using System.Diagnostics;`。程序和采样方法都预热后，在第一笔前和主控观察到末笔完成后各取一次快照，不把打印和关机算进去。把下面片段放进局部函数 `(TimeSpan cpu, long bytes, int gen0, long stamp) Sample()`，分别调用 `var before = Sample();` 和 `var after = Sample();`。

```csharp
process.Refresh();
TimeSpan cpu = process.TotalProcessorTime;
long bytes = GC.GetTotalAllocatedBytes(precise: true);
int gen0 = GC.CollectionCount(0);
long stamp = Stopwatch.GetTimestamp();
return (cpu, bytes, gen0, stamp);
```

2. 用 `(after.bytes - before.bytes) / (double)n` 求每笔分配。用 `(after.cpu - before.cpu).TotalSeconds` 除以 `Stopwatch.GetElapsedTime(before.stamp, after.stamp).TotalSeconds` 得平均占核。`gen0` 差是第 0 代回收次数，既不是字节数也不是暂停时间。资源窗口含通知和采样开销，单独注明。
3. 两个实现分别测至少三轮。然后只对其中一个实现临时打开逐笔字符串构造并保留可观察的用途，比较分配是否变化。这个扰动实验不能混入主结果。

**想一想**　若只在发布者线程调用 `GC.GetAllocatedBytesForCurrentThread()`，消费线程里创建的字符串能算进去吗？改用进程读数后，能否断言所有分配都来自队列本身？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　例子是 32 字节/笔、平均 1.5 核。每种实现留三轮原始差值和换算结果，能独立复算一轮。`gen0` 差为 0 也不能说明没有分配。若差异小于各自波动，就写“目前看不出稳定差异”。

**参考思路**　当前线程的读数会漏掉其他线程，异步方法的前后两次采样甚至可能在不同线程上。总分配量还包括账本、运行时和测量本身。用同样的采样窗口对照，别把差值全部归给库。

</details>

[上一天：完成吞吐量](../Day1/README.md) · [课程目录](../../README.md) · [下一天：从单笔到尾延迟](../Day3/README.md)
