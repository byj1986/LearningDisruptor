# D02 把计算交给线程

第 1 周 · 第 2 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-1-周)

[上一天：第一张账单](../Day1/README.md) · [课程目录](../../README.md) · [下一天：用任务取回结果](../Day3/README.md)

沿用第一天的四笔金额和求和算法，只换执行计算的人。今天要分清“已经让他开始”和“他已经做完”。

> **先预测**　主流程在 `Start()` 返回后打印 A，工作线程算完打印 W。A 和 W 谁先？你觉得打印小票的 B 最早能放在哪里？

## 开始前

在同步 `Main` 内写下面的实验。先把 [D01](../Day1/README.md) 的局部函数 `Sum` 写在最前面，保留函数本身即可。不要复制 D01 的打印和调用语句。

写好后，从仓库根目录运行 [ThreadJoinLab](ThreadJoinLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week1/Day2/ThreadJoinLab.csproj
```

## 1. 画出两条执行路线

`new Thread(...)` 准备一条工作线程。`() => { ... }` 是交给它执行的代码，创建对象时还没开始算。`Start()` 让工作线程有机会运行。`Join()` 会让调用它的线程停在这里，等目标线程结束才返回。

```csharp
int[] amounts = { 100, 200, 50, 150 };
long result = 0;
var worker = new Thread(() =>
{
    result = Sum(amounts);
    Console.WriteLine("W 工作线程算完");
});

worker.Start();
Console.WriteLine("A 已启动");
worker.Join();
Console.WriteLine($"B 小票合计 {result} 分");
```

在纸上画两列。左列写主流程从 `Start` 到 B 的步骤，右列写工作线程赋值和打印 W。用箭头标出哪两个动作之间必须有先后。先别给 A 和 W 连线。

## 2. 只移动一条日志

运行三次，每次只记 A、W、B。再把打印 A 的语句移到 `worker.Join();` 之后、B 之前，重新运行。两种写法各允许哪些顺序？即使实测三次都一样，也要从代码推理。

**想一想**　回到原写法。若把 B 移到 `Join()` 前，`result` 有没有可能还是 0？写出一种执行顺序。只在纸上推演，保留程序中安全的读取位置。

## 3. 解释你看到了什么

给 A 和 W 各加一次 `Environment.CurrentManagedThreadId`。线程号能帮你确认谁在执行。两条路线可以交错推进叫**并发**，真的在同一时刻执行叫**并行**。仅靠几行日志能判断哪一件事？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　原版允许 A → W → B 或 W → A → B。移动 A 后只允许 W → A → B。两版都应得到 500 分。线程号能区分执行者，不能证明两者在同一时刻运行。

**参考思路**　主流程可能刚启动工作线程就跑到提前的 B，此时还没人写入合计，因而可能读到 0。原版在 `Join()` 正常返回后才读。W 是给人看的日志，代码真正依赖的是线程结束。明天用任务把“是否结束”和“结果是多少”放到一起。

</details>

[上一天：第一张账单](../Day1/README.md) · [课程目录](../../README.md) · [下一天：用任务取回结果](../Day3/README.md)
