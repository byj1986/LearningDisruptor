# D03 用任务取回结果

第 1 周 · 第 3 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-1-周)

[上一天：把计算交给线程](../Day2/README.md) · [课程目录](../../README.md) · [下一天：等待时谁能继续做事](../Day4/README.md)

昨天要自己准备一个变量让工作线程写入。今天让计算直接返回金额，再从代表这次计算的任务取回结果。

> **先预测**　沿用 100、200、50、150 分四笔输入。刚提交任务就检查它有没有结束，结果一定是 `False` 吗？计算成功后能拿到的金额会随检查时机变化吗？

## 开始前

今天用 `static async Task Main()`。`async` 允许方法中写 `await`。把 [D01 的 `Sum`](../Day1/README.md) 局部函数放在方法体里，再写下方几行。

写好后，从仓库根目录运行 [TaskResultLab](TaskResultLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week1/Day3/TaskResultLab.csproj
```

## 1. 把计算和结果分开命名

`Task.Run` 把这次求和交给线程池。线程池是一组能反复执行工作的线程。`Task<long>` 代表一次完成时能给出 `long` 结果的操作，它也可能失败或被取消。

```csharp
int[] amounts = { 100, 200, 50, 150 };
Task<long> job = Task.Run(() => Sum(amounts));
Console.WriteLine($"检查时已结束 {job.IsCompleted}");
long result = await job;
Console.WriteLine($"小票合计 {result} 分");
```

把 `job` 和 `result` 的类型分别写在笔记里。`IsCompleted` 只回答检查这一刻任务是否已结束。`await job` 在这段代码里负责等到结束，并在成功时取出金额。

## 2. 自己加第二个任务

在第一次 `await` 之前，再创建一个 `Task<long> other`，只计算一笔 70 分的订单。可以用 `Sum(new int[] { 70 })`。让两个任务各自返回结果，主流程分别等待并打印。不要让两个任务同时给同一个总数做加法。

## 3. 改动启动位置

把创建 `other` 的语句移到 `long result = await job;` 之后。对照两版，标出另一笔计算最早能从哪条语句开始。若要观察线程号，把 `Console.WriteLine(Environment.CurrentManagedThreadId);` 写在 `Sum` 函数体开头。

**想一想**　如果两笔计算都打印了同一个线程号，能断定只创建了一个任务吗？两种写法里，哪一种允许两个任务的计算时间重叠？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　`job` 是 `Task<long>`，`result` 是 `long`。检查时可能为真或假，原四笔结果都是 500，另一笔是 70。两种启动顺序都应取到两份结果。

**参考思路**　同一个线程可以先后执行多个任务。先创建两个任务，再分别等待，允许计算重叠。等第一项完成后才创建第二项，两次计算就有先后约束。线程号和一次运行的日志都不能替代这条判断。

</details>

[上一天：把计算交给线程](../Day2/README.md) · [课程目录](../../README.md) · [下一天：等待时谁能继续做事](../Day4/README.md)
