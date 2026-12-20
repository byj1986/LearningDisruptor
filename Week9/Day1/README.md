# D41 先有标准答案

第 9 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-9-周)

[上一天：等待策略和处理器时间](../../Week8/Day5/README.md) · [课程目录](../../README.md) · [下一天：合成单处理器版本](../Day2/README.md)

## 开始前

从 [Program.cs](Program.cs) 开始。先写一个没有并发的正确版本，再接入框架。两个版本都用[统一规格](../../Disrupt学习计划.md)，不引入数据库、网络、随机输入或第三方测量工具。

从仓库根目录运行 [ReferenceLedgerLab](ReferenceLedgerLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week9/Day1/ReferenceLedgerLab.csproj
```

## 今日实验

如果两种框架都把第一笔算错，它们仍可能彼此一致。先手算边界，再用单线程程序得到独立的参考结果。金额统一用整数分，`long` 用来保存累计值。

```csharp
static (long ok, long invalid, long amount, long fee) Expected(int n, bool check)
{
    long ok = 0, invalid = 0, amount = 0, fee = 0;
    for (int id = 0; id < n; id++)
    {
        if (check && id % 10 == 0) { invalid++; continue; }
        ok++;
        amount += 100;
        fee += 10;
    }
    return (ok, invalid, amount, fee);
}
```

1. 把这段作为静态方法放在 `Program` 类内，或作为顶级程序的局部函数。先算 `n = 0, 1, 10, 11, 20`，再从入口打印同样的调用。`check = false` 表示全部有效。
2. 另用公式交叉检查：从 0 开始，启用校验时无效数为 `(n + 9L) / 10`（非负整数除法）。核对编号 0 和 10 会在哪一组首次出现。
3. 现在写实际业务类 `Ledger`，带 `Apply(long id, int amount)` 方法。按同样的规则累加四项，同时累加所有输入的编号和；正确性模式下再记录编号列表。不要直接调用 `Expected` 伪造处理结果。

**过关**：开启校验时，10 笔有 1 笔无效，11 笔有 2 笔无效，20 笔得到 `(18, 2, 1800, 180)`；全有效 20 笔得到 `(20, 0, 2000, 200)`。

**想一想：为什么既看编号列表又看汇总？**

<details>
<summary>先自己回答，再展开</summary>

列表能找出具体哪一笔漏了或重复了；汇总能发现规则用错。两类错误不能仅靠同一个总数检测。

</details>

[上一天：等待策略和处理器时间](../../Week8/Day5/README.md) · [课程目录](../../README.md) · [下一天：合成单处理器版本](../Day2/README.md)
