# D02 启动与汇合

第 1 周 · 第 2 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-1-周)

[上一天：同步调用](../Day1/README.md) · [课程目录](../../README.md) · [下一天：用任务取回结果](../Day3/README.md)

## 开始前

直接运行本项目即可观察 `AccumulateCompareV2()`。在 [Exercise.Part1.cs](Exercise.Part1.cs) 中找它的实现；[线程扩展练习](Part1.Threads.cs) 留到最后看。

从仓库根目录运行 [ThreadJoinLab](ThreadJoinLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week1/Day2/ThreadJoinLab.csproj
```

## 今日实验

如果请另一个人算账，你说完“开始吧”，并没有拿到答案。`new Thread(...)` 准备一条执行路线，`Start()` 让它可以被调度，`Join()` 让调用线程等到它结束。`()` 后的 `=>` 表示“稍后执行右边这段代码”。

1. 只启用 `AccumulateCompareV2();`。先把下面的简化版本与方法内的三轮循环对照，再运行现有方法。

```csharp
long sum = 0;
var worker = new Thread(() => { sum = AccumulateCore(1, 4); });
worker.Start();
Console.WriteLine("A：已经启动");
worker.Join();
Console.WriteLine($"B：已结束，结果 {sum}");
```

2. 在 V2 的日志里圈出“已启动”“计算完成”“Join 完成”。哪些行来自同一线程？只把工作线程内部打印的编号当作执行者的编号。
3. 将主流程的“已启动”标记挪到 `Join` 后，再跑三轮。比较两种写法允许出现的顺序。不要把 `Join` 换成睡一段时间。

**过关**：V2 每轮最后都读到 5000050000。“计算完成”可以早于主流程的“已启动”日志，即使你这次没看到。两条路线可以交错推进叫**并发**；真的在同一时刻执行才叫**并行**。日志先后不能证明并行。

**想一想：工作线程已经打印了结果，主流程为什么还要 Join？**

<details>
<summary>先自己回答，再展开</summary>

打印是给人看的，不能让主流程自动停下来。即使工作很快，也需要一个程序能依赖的完成边界。`Join` 等线程结束，会占住调用线程，但不会把工作线程的未捕获异常转交给调用方。

</details>

[上一天：同步调用](../Day1/README.md) · [课程目录](../../README.md) · [下一天：用任务取回结果](../Day3/README.md)
