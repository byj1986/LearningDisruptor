# D03 用任务取回结果

第 1 周 · 第 3 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-1-周)

[上一天：启动与汇合](../Day2/README.md) · [课程目录](../../README.md) · [下一天：异步等待](../Day4/README.md)

## 开始前

本项目自带求和方法和 [V3 示例](Exercise.Part1.cs)。默认入口调用 `await AccumulateCompareV3();`。任务和线程池的扩展示例分别在 [Part3](Part3.TaskBasedAsync.cs) 和 [Part4](Part4.ThreadPool.cs)。

从仓库根目录运行 [TaskResultLab](TaskResultLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week1/Day3/TaskResultLab.csproj
```

## 今日实验

昨天要自己准备变量装结果。今天拿到一张“取件单”：`Task<long>` 表示一次最终会给出 `long`、失败或取消的操作。线程是执行者，任务是对操作的描述。**线程池**是一组可以反复接活的线程。

1. 只启用 `await AccumulateCompareV3();`，先看第一个 `Task<long>`。`Task.Run` 把计算交给线程池，`await` 在这里先读作“等好并取出结果”。
2. 暂时用以下片段替换这次调用，先写出 `job` 与 `value` 各自的类型。`IsCompleted` 是此刻的一张快照。

```csharp
Task<long> job = Task.Run(() => AccumulateCore(1, 4));
Console.WriteLine(job.IsCompleted);
long value = await job;
Console.WriteLine(value);
```

3. 把求和范围换大。在任务内部和启动它的地方分别打印 `Environment.CurrentManagedThreadId`。最后恢复 V3，找出哪两个任务是先启动、后一起等的。

**过关**：能解释为什么第一行可以是 `True` 或 `False`，第二行必须是 10（小样本）。V3 有三次求和，每次都用自己的局部变量，没有共同修改总数。

**想一想：三个 Task 一定需要三条新线程吗？**

<details>
<summary>先自己回答，再展开</summary>

不一定。线程池可以复用线程，同一线程可以先后运行多个任务。有的任务只是表示一段等待，例如明天的计时器，等待期间不需要一条专用线程。

</details>

[上一天：启动与汇合](../Day2/README.md) · [课程目录](../../README.md) · [下一天：异步等待](../Day4/README.md)
