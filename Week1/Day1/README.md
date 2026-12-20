# D01 同步调用

第 1 周 · 第 1 天 · 约 45 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-1-周)

[课程目录](../../README.md) · [下一天：启动与汇合](../Day2/README.md)

## 开始前

在 [Program.cs](Program.cs) 的 `Exercise` 区域开始，默认已调用 `AccumulateCore(1, 4)`。方法在 [Exercise.Part1.cs](Exercise.Part1.cs) 中。今天只看同步调用。

从仓库根目录运行 [ConcurrencyLab](ConcurrencyLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week1/Day1/ConcurrencyLab.csproj
```

## 今日实验

在计算器上按下等号，拿到结果才做下一步。这就是今天的**同步调用**。运行起来的这个程序叫进程；其中沿着代码执行的一条路线叫线程。今天先只看主流程这一条。

1. 用下面三行替换 `Exercise` 区域的默认调用。先在纸上把 `AccumulateCore(1, 4)` 的每轮 `sum` 写出来，再运行。

```csharp
Console.WriteLine("A：准备求和");
long result = AccumulateCore(1, 4);
Console.WriteLine($"B：得到 {result}");
```

2. 在 `sum += i` 处打断点，观察 `i` 和 `sum`。执行到 `return` 后，下一行回到哪里？不使用调试器也可以在循环里临时打印这两个值。
3. 把三行换成 `AccumulateSync();`，去掉循环里的打印。这个方法调用的是 `AccumulateCore(0, 100000)`。从 0 开始不改变和。用 `100000L * 100001 / 2` 复核，`L` 让乘法从一开始就用长整数。

**过关**：小样本依次累加到 1、3、6、10；大样本是 5000050000。若控制台空白，先确认保存了文件、运行的是本项目且没有注释掉全部调用。今天不用比较速度。

**想一想：为什么第二行没有另写一条“等待完成”？**

<details>
<summary>先自己回答，再展开</summary>

`AccumulateCore` 是普通的同步方法。它正常返回时，计算已经结束，返回值赋给 `result`，然后才会执行 B。如果方法抛出了未捕获的异常，B 就不会照常执行。

</details>

[课程目录](../../README.md) · [下一天：启动与汇合](../Day2/README.md)
