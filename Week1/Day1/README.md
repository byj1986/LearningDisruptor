# 第 1 周｜线程、任务与等待

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 1 周阅读](../../阅读资料.md#第-1-周)

[D01 同步调用](#d01-同步调用) · [D02 启动与汇合](#d02-启动与汇合) · [D03 用任务取回结果](#d03-用任务取回结果) · [D04 异步等待](#d04-异步等待) · [D05 等齐与观察异常](#d05-等齐与观察异常)

## 开始前

这一周只改一个求和程序。先知道答案应该是多少，再换执行方式。到周五，你应该能指出哪一行之后可以放心读结果，哪一行能收到异常。

打开 [Program.cs](Program.cs)，找到最下面的 `#region Exercise`。注释掉 `await AccumulateCompareV5();`（这个方法目前是空的），每天只打开当天的一行。方法都在 [Exercise.Part1.cs](Exercise.Part1.cs)，其他 `Part` 文件暂时跳过。`Main` 签名里的 `async Task` 保持原样，第四天再解释。

从仓库根目录运行 [ConcurrencyLab](ConcurrencyLab.csproj)：

```powershell
dotnet run -c Release --project ./Week1/Day1/ConcurrencyLab.csproj
```

## D01 同步调用

第 1 周 · 第 1 天 · 约 45 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-1-周)

在计算器上按下等号，拿到结果才做下一步。这就是今天的**同步调用**。运行起来的这个程序叫进程；其中沿着代码执行的一条路线叫线程。今天先只看主流程这一条。

1. 在 `Exercise` 区域写下面三行。先在纸上把 `AccumulateCore(1, 4)` 的每轮 `sum` 写出来，再运行。

```csharp
Console.WriteLine("A：准备求和");
long result = AccumulateCore(1, 4);
Console.WriteLine($"B：得到 {result}");
```

2. 在 `sum += i` 处打断点，观察 `i` 和 `sum`。执行到 `return` 后，下一行回到哪里？不使用调试器也可以在循环里临时打印这两个值。
3. 把三行换成 `AccumulateSync();`，去掉循环里的打印。这个方法调用的是 `AccumulateCore(0, 100000)`。从 0 开始不改变和。用 `100000L * 100001 / 2` 复核，`L` 让乘法从一开始就用长整数。

**过关**：小样本依次累加到 1、3、6、10；大样本是 5000050000。若控制台空白，先确认保存了文件、运行的是本项目且不再只调用 V5。今天不用比较速度。

**想一想：为什么第二行没有另写一条“等待完成”？**

<details>
<summary>先自己回答，再展开</summary>

`AccumulateCore` 是普通的同步方法。它正常返回时，计算已经结束，返回值赋给 `result`，然后才会执行 B。如果方法抛出了未捕获的异常，B 就不会照常执行。

</details>

[目录](../../README.md) · [下一天：启动与汇合](#d02-启动与汇合)

## D02 启动与汇合

第 1 周 · 第 2 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-1-周)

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

[上一天](#d01-同步调用) · [目录](../../README.md) · [下一天：用任务取回结果](#d03-用任务取回结果)

## D03 用任务取回结果

第 1 周 · 第 3 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-1-周)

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

[上一天](#d02-启动与汇合) · [目录](../../README.md) · [下一天：异步等待](#d04-异步等待)

## D04 异步等待

第 1 周 · 第 4 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-1-周)

`Thread.Sleep` 让当前线程停工。`Task.Delay` 先返回一个计时任务。`await` 遇到尚未完成的任务时，可以暂停当前方法，把控制权交还调用者；方法中依赖结果的后半段以后再继续。已经完成时可以直接往下走。

1. 启用 `await AccumulateCompareV4();`。只看前半段：哪一条日志可以写在启动计时器和等待结束之间？最后那条测试异常留到明天。
2. 改为下面的小实验。这里用一个自己控制完成时机的任务代替计时器。`SetResult` 相当于宣布“现在可以继续”。

```csharp
static async Task Watch(Task ready)
{
    Console.WriteLine("A");
    await ready;
    Console.WriteLine("B");
}
var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
Task watching = Watch(gate.Task);
Console.WriteLine("C");
gate.SetResult();
await watching;
```

3. 只把 `Watch(gate.Task)` 改成 `Watch(Task.CompletedTask)`。先预测再运行。保留 `await watching`，让 `Main` 等工作结束。

**过关**：第一轮 A、C、B；第二轮 A、B、C。若第一轮卡住，检查是否在 `SetResult` 之前就 `await watching`，这样谁还能发通知？

**想一想：异步是不是让 await 后面那行先执行？**

<details>
<summary>先自己回答，再展开</summary>

不是。B 仍要等 `ready` 完成。能先做别的事的是调用方。`async` 允许方法使用 `await`，本身不要求新建线程，也不承诺恢复时更换线程。

</details>

[上一天](#d03-用任务取回结果) · [目录](../../README.md) · [下一天：等齐与观察异常](#d05-等齐与观察异常)

## D05 等齐与观察异常

第 1 周 · 第 5 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-1-周)

把 1～10 拆成 1～5 和 6～10。两边各算各的，最后汇总。`Task.WhenAll` 给你一个代表“全部结束”的任务。等齐这件事和每项都成功是两个问题。

1. 在 `Main` 的练习区写下面的代码，对照 V3。把 `left`、`right` 的传参顺序对调，观察数组。

```csharp
Task<long> left = Task.Run(() => AccumulateCore(1, 5));
Task<long> right = Task.Run(() => AccumulateCore(6, 10));
long[] parts = await Task.WhenAll(left, right);
Console.WriteLine($"{parts[0]} + {parts[1]} = {parts.Sum()}");
```

2. 另跑一次 V4，找到 `ThrowException` 和对应的 `catch`。然后单独做下面这轮，先猜哪条日志一定在后面。

```csharp
Task bad = Task.FromException(new InvalidOperationException("订单格式错误"));
Task good = Task.Run(async () => { await Task.Delay(50); Console.WriteLine("另一项结束"); });
try { await Task.WhenAll(bad, good); }
catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); }
```

3. 合上示例，用自己的话说明同步方法、线程和任务各在哪里取结果。重写一次拆分求和，故意把右半段从 5 开始，看看怎么发现重复。

**本周过关**：得到 15 和 40，合计 55；重复 5 会得到 60。结果数组按传参顺序排列。错误轮先看到“另一项结束”，后看到异常。若解释不清哪一行等谁，回到昨天的 A、B、C。

**想一想：等全部任务成功结束，能保证共同修改的计数正确吗？**

<details>
<summary>先自己回答，再展开</summary>

不能。这里正确的关键是各算各的、等齐后才相加。要是两个任务都先读到同一个旧值，再各自写回旧值加一，最后可能只多了 1。下周亲手拆开这三步。

</details>

[上一天](#d04-异步等待) · [目录](../../README.md) · [下一天：丢掉的一次加法](../../Week1/Day2/README.md#d06-丢掉的一次加法)
