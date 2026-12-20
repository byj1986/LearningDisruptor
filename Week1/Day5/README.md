# D05 等齐与观察异常

第 1 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-1-周)

[上一天：异步等待](../Day4/README.md) · [课程目录](../../README.md) · [下一天：丢掉的一次加法](../../Week2/Day1/README.md)

## 开始前

在 [Program.cs](Program.cs) 中用下面的代码替换 `await AccumulateCompareV5();`，也可以在 [V5 空方法](Exercise.Part1.cs) 内练习。V3 与 V4 分别在 [D03](../Day3/README.md) 和 [D04](../Day4/README.md)，本项目自带求和方法。

从仓库根目录运行 [WhenAllLab](WhenAllLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week1/Day5/WhenAllLab.csproj
```

## 今日实验

把 1～10 拆成 1～5 和 6～10。两边各算各的，最后汇总。`Task.WhenAll` 给你一个代表“全部结束”的任务。等齐这件事和每项都成功是两个问题。

1. 在 `Main` 的练习区写下面的代码，对照 V3。把 `left`、`right` 的传参顺序对调，观察数组。

```csharp
Task<long> left = Task.Run(() => AccumulateCore(1, 5));
Task<long> right = Task.Run(() => AccumulateCore(6, 10));
long[] parts = await Task.WhenAll(left, right);
Console.WriteLine($"{parts[0]} + {parts[1]} = {parts.Sum()}");
```

2. 另运行一次 D04 项目里的 V4，找到 `ThrowException` 和对应的 `catch`。然后单独做下面这轮，先猜哪条日志一定在后面。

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

[上一天：异步等待](../Day4/README.md) · [课程目录](../../README.md) · [下一天：丢掉的一次加法](../../Week2/Day1/README.md)
