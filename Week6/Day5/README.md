# D30 哪些事可以并行

第 6 周 · 第 5 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-6-周)

[上一天：找到真正的完成点](../Day4/README.md) · [课程目录](../../README.md) · [下一天：两个生产者](../../Week7/Day1/README.md)

> **先预测**　校验和报价并列执行。编号 10 金额 100 分，报价按金额的十分之一计算，编号能被 10 整除的订单免收费用。请分别预测候选费用和最终费用。

## 开始前

把自己写的 [D29 三阶段程序](../Day4/README.md)复制到 [Program.cs](Program.cs)，保留原输出作为对照。箭头表示右边的阶段需要等左边，两个分支之间没有箭头。

```text
           ┌─→ Check ─┐
发布订单 ──┤          ├─→ Summary
           └─→ Quote ─┘
```

写好后，从仓库根目录运行 [DiamondPipelineLab](DiamondPipelineLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week6/Day5/DiamondPipelineLab.csproj
```

## 把校验和报价拆成两个独立步骤

昨天的 `Charge` 读取 `Valid`，不能直接与校验并排。一条支路判断合规，另一条只算“如果有效应该收多少”，最后由汇总器做决定。这就是两条支路汇合的菱形结构。

1. 给事件加 `public int Candidate;`。把 `Charge` 改为 `Quote`，它只读 `Amount`，只写 `Candidate = Amount / 10`。校验器仍然只读编号、只写 `Valid`。发布前重置 `Valid`、`Candidate` 和 `Fee`。
2. 在 `Summary` 开头计算 `e.Fee = e.Valid ? e.Candidate : 0;`，其余核算不变。保留 `check`、`summary`，用 `var quote = new Quote();` 替换原 `charge` 的创建，在就绪检查里也用 `quote` 替换 `charge`。按下方代码注册。两个前置都报告了相应进度，汇总才可处理。

```csharp
pipeline.HandleEventsWith(check, quote).Then(summary);
```

3. 运行 20 和 1000 笔，与昨天逐项对比。单独记录编号 10 的候选费用、实际费用。如果不符，检查 `Quote` 有没有读取 `Valid`。
4. 单独开一轮验证依赖。先在图上圈出当 `Check` 暂停时仍能继续的阶段。使用注册时的 `check` 和 `quote` 实例读取进度。按 [D27](../Day2/README.md) 只暂停校验序号 0，这一轮只发 4 笔。限时等报价进度到 3，检查 `pipeline.GetSequenceValueFor(summary)`。`finally` 放行再排空。交换暂停方复跑是选做。

**想一想**　若直接把 D28 的 `Charge` 和 `Check` 并列注册，编号 2 明明有效，为什么也可能被收 0 分？请列出 `Check`、`Quote`、`Summary` 各自读取和写入的字段，说明现在哪两个阶段可以并行。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　编号 10 的候选为 10、实际为 0。20 笔费用 180 分，1000 笔费用 9000 分，其他汇总也与 D29 一致。暂停轮报价能到 3，校验和汇总都停在 -1。放行后 4 笔都能处理。

**参考思路**　生产者把 `Valid` 重置为假后，旧 `Charge` 可能抢在校验前读到假。现在 `Check` 读 `Id`、写 `Valid`，`Quote` 读 `Amount`、写 `Candidate`，两者可以并行。`Summary` 等两边完成，读校验结果和报价，再写 `Fee` 并记账。是否更快还要测量。

</details>

## 本周独立题

**让两种连接方式算同一张小票**　用[五笔小票](../../Disrupt学习计划.md#五笔小票)分别运行串行版和分支版。这次金额不再固定为 100 分。编号能被 10 整除的订单无效，有效订单按每笔金额的十分之一计费。写出每笔的候选费用和实际费用，再核对两版的有效金额和总费用。

卡住时回看[D28 的收费规则](../Day3/README.md)和 [D29 的汇总](../Day4/README.md)。

<details>
<summary>独立题作答后再核对</summary>

候选费用依次是 10、20、5、15、10 分。10 号无效，实收依次是 0、20、5、15、10 分。两版都应有 4 笔有效、1 笔无效，有效金额 500 分、费用 50 分。若得到 40 分，检查是否把费用写死成了 10。

</details>

[上一天：找到真正的完成点](../Day4/README.md) · [课程目录](../../README.md) · [下一天：两个生产者](../../Week7/Day1/README.md)
