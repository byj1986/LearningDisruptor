# D06 丢掉的一次加法

第 2 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-2-周)

[上一天：等齐与观察异常](../../Week1/Day5/README.md) · [课程目录](../../README.md) · [下一天：锁住完整的一步](../Day2/README.md)

## 开始前

在本项目的 `Main` 中用实验替换 `await Task.CompletedTask;`，保留 `async Task Main()`。两段代码分开运行，避免重复声明变量。

从仓库根目录运行 [RaceConditionLab](RaceConditionLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week2/Day1/RaceConditionLab.csproj
```

## 今日实验

**共享**是两段工作都能碰到同一份数据。`count++` 在纸上要分成读旧值、算新值、写回三步。结果会因这些步骤的穿插而改变，这种问题叫竞态条件。

1. 先不启动任务。模拟两个人同时看到余额 0，各存 1 元。这段代码刻意安排了一个可能的顺序。

```csharp
int count = 0;
int oldA = count;
int oldB = count;
count = oldA + 1;
count = oldB + 1;
Console.WriteLine(count);
```

2. 另起一轮，改成两个真正的任务。`Add` 写在 `Main` 内，所以两个任务都访问外面的同一个 `count`。

```csharp
int count = 0;
void Add() { for (int i = 0; i < 100_000; i++) count++; }
await Task.WhenAll(Task.Run(Add), Task.Run(Add));
Console.WriteLine(count);
```

3. 重跑几次。不要在循环里打印。再把第一段的 `oldB` 取值移到 A 写回之后，比较结果。

**过关**：能让纸上模拟稳定得到 1 和 2，指出被覆盖的那次写入。真实任务期望 200000，即使每次刚好正确也算实验完成，前提是能解释反例。

**想一想：把 WhenAll 换成两个单独的 await 就安全了吗？**

<details>
<summary>先自己回答，再展开</summary>

如果两项都已启动，改等待顺序不能阻止交错。如果先等完第一项再启动第二项，确实避免了本例的并发修改，但也放弃了重叠执行。

</details>

[上一天：等齐与观察异常](../../Week1/Day5/README.md) · [课程目录](../../README.md) · [下一天：锁住完整的一步](../Day2/README.md)
