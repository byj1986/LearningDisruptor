# D47 速度的资源成本

第 10 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-10-周)

[上一天：完成吞吐量](../Day1/README.md) · [课程目录](../../README.md) · [下一天：从单笔到尾延迟](../Day3/README.md)

## 开始前

把 [D46 的练习](../Day1/Program.cs)中已跑通的代码复制到今天的 [Program.cs](Program.cs)，保留原项目作为对照。

从仓库根目录运行 [ResourceBenchmark](ResourceBenchmark.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week10/Day2/ResourceBenchmark.csproj
```

## 今日实验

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

[上一天：完成吞吐量](../Day1/README.md) · [课程目录](../../README.md) · [下一天：从单笔到尾延迟](../Day3/README.md)
