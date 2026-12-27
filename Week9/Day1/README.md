# D41 先有标准答案

第 9 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-9-周)

[上一天：等待策略和处理器时间](../../Week8/Day5/README.md) · [课程目录](../../README.md) · [下一天：合成单处理器版本](../Day2/README.md)

> **先预测**　从编号 0 开始，能被 10 整除的编号无效。发 10 笔和发 11 笔，最后的编号分别是什么？各有几笔无效？

## 开始前

从 [Program.cs](Program.cs) 开始。先写一个没有并发的正确版本，再接入框架。后面的 Disruptor 和 Channel 都用[统一规格](../../Disrupt学习计划.md#订单规格)，不引入数据库、网络、随机输入或第三方测量工具。

写好后，从仓库根目录运行 [ReferenceLedgerLab](ReferenceLedgerLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week9/Day1/ReferenceLedgerLab.csproj
```

## 给账本写一份独立的参考结果

如果两种框架都把第一笔算错，它们仍可能彼此一致。先手算边界，再用单线程程序得到独立的参考结果。输入编号为 0 到 `n - 1`，每笔 100 分。开启校验才排除编号能被 10 整除的订单，只有有效单累计金额，每笔有效单按 `amount / 10` 计费（整数除法），这组等额输入每笔收 10 分。所有累计值用 `long`。

先手算 `n = 0, 1, 10, 11, 20`。写出四个结果，依次为有效数、无效数、有效金额和费用。下面是专门用于等额输入的参考函数，和你要实现的 `Ledger` 分开保存。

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

1. 把这段作为静态方法放在 `Program` 类内，或作为顶级程序的局部函数。从入口打印五组调用并对照手算表。`check = false` 表示全部有效。
2. 另用公式交叉检查。从 0 开始，启用校验时无效数为 `(n + 9L) / 10`（非负整数除法）。核对编号 0 和 10 会在哪一组首次出现。
3. 自己写 `Ledger` 类。构造时传入 `bool check` 和 `bool recordIds`，每轮创建新实例。`Apply(long id, int amount)` 每调用一次就累加 `IdSum`，若 `recordIds` 为真还要追加到 `List<long> Ids`。这两步包含无效订单。再按规则更新 `Ok`、`Invalid`、`Amount`、`Fee`，有效金额累加实参 `amount`，费用累加 `amount / 10`。`Expected` 中的常数只用于每笔 100 分的对照组。
4. 用普通 `for` 循环逐笔调用 `Apply`，把四项业务结果与 `Expected` 比较，另核对 `IdSum == (long)n * (n - 1) / 2` 和完整编号列表。`Expected` 只做对照，不参与实际记账。

**想一想**　若账本实际收到的编号是 `0,0,3,3`，预期为 `0,1,2,3`，关闭业务校验且每笔 100 分。哪些汇总值会相同？还需保留什么才能发现错单？反过来，编号都正确就能证明金额正确吗？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　开启校验时，`n = 0, 1, 10, 11, 20` 对应的无效数依次是 0、1、1、2、2。10 笔的最后编号是 9，11 笔的最后编号是 10。20 笔时四项为 `(18, 2, 1800, 180)`，全有效时为 `(20, 0, 2000, 200)`。两组编号和都是 190。

**参考思路**　两边都是 4 笔有效、0 笔无效、金额 400 分、费用 40 分、编号和 6。逐个核对编号才能发现重复和缺失。即使编号正确，某笔金额也可能填错，所以还要核对业务汇总。

</details>

[上一天：等待策略和处理器时间](../../Week8/Day5/README.md) · [课程目录](../../README.md) · [下一天：合成单处理器版本](../Day2/README.md)
