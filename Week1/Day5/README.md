# D05 等齐两份结果再出账

第 1 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-1-周)

[上一天：等待时谁能继续做事](../Day4/README.md) · [课程目录](../../README.md) · [下一天：丢掉的一次加法](../../Week2/Day1/README.md)

收银台把四笔订单分给两个人计算。今天你来决定怎么合并结果、怎么处理其中一份失败，以及如何证明没有重复记账。

> **先预测**　左边计算 100、200，右边计算 50、150。换掉两份结果的排列顺序，会影响合计吗？其中一份失败时还能直接打印小票吗？

## 开始前

使用 `static async Task Main()`，先写好 [D01 的 `Sum`](../Day1/README.md)。下面两轮分别运行。

写好后，从仓库根目录运行 [WhenAllLab](WhenAllLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week1/Day5/WhenAllLab.csproj
```

## 1. 先自己写，再看提示

用 [D03](../Day3/README.md) 的方法创建两个 `Task<long>`，分别叫 `left` 和 `right`。在两项都启动后，再用 `long[] parts = await Task.WhenAll(left, right);` 等齐。打印两个分项和合计，与第一天的手算表核对。

<details>
<summary>卡在任务的写法时展开</summary>

```csharp
Task<long> left = Task.Run(() => Sum(new int[] { 100, 200 }));
Task<long> right = Task.Run(() => Sum(new int[] { 50, 150 }));
long[] parts = await Task.WhenAll(left, right);
Console.WriteLine($"{parts[0]} + {parts[1]} = {parts[0] + parts[1]}");
```

</details>

把 `WhenAll(left, right)` 改成 `WhenAll(right, left)`。记录数组和合计各有什么变化。再故意把 200 同时放进两组，看看两个任务都成功时还会不会出错。

## 2. 一份失败，另一份还没结束

`Task.FromException` 直接给出一个失败任务。`try` 里的等待如果报告指定的异常，就会进入 `catch`。先猜下面两条日志的顺序。

```csharp
Task bad = Task.FromException(new InvalidOperationException("金额格式错误"));
Task good = Task.Run(async () =>
{
    await Task.Delay(50);
    Console.WriteLine("另一份算完");
});
try { await Task.WhenAll(bad, good); }
catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); }
```

**想一想**　`bad` 创建时就失败了。`catch` 能在“另一份算完”之前打印错误吗？请说出 `await Task.WhenAll(bad, good)` 在等什么。如果改成先 `await bad;` 再 `await good;`，第一个等待抛错后，控制流会走到第二个等待吗？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　原顺序得到 300 和 200，交换后是 200 和 300。合计都是 500。重复 200 会得到 700。数组按传入任务的顺序排列，不能由此推断谁先算完。

**参考思路**　`WhenAll` 返回组合任务，要等所有任务都结束才完成。这里先显示“另一份算完”，再显示“金额格式错误”。若在同一个 `try` 里先等 `bad`，抛错会直接转到 `catch`，即使 `good` 已启动也可能没人再观察它。

</details>

## 本周独立题

**小票多了一笔**　在 D01 的四笔后追加编号 14、金额 100 分的订单。看一眼[五笔小票](../../Disrupt学习计划.md#五笔小票)，合上示例，自己把五笔分成两组，先启动两个任务，再等齐出一张小票。写下每组的编号和小计。故意让编号 11 同时出现在两组，再核对一次。为什么 `WhenAll` 不能替你发现这次错误？

卡住时回看[D03 的启动时机](../Day3/README.md)。

<details>
<summary>独立题作答后再核对</summary>

若按前两笔、后三笔划分，两组各 300 分，正确合计 600 分。重复编号 11 后为 800 分。分组可以不同，但五个编号必须各出现一次。`WhenAll` 只知道任务有没有结束，不知道分组是否正确。

</details>

[上一天：等待时谁能继续做事](../Day4/README.md) · [课程目录](../../README.md) · [下一天：丢掉的一次加法](../../Week2/Day1/README.md)
