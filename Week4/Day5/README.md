# D20 填到一半出错

第 4 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-4-周)

[上一天：申请不等于发布](../Day4/README.md) · [课程目录](../../README.md) · [下一天：找到回绕的那一格](../../Week5/Day1/README.md)

> **先预测**　输入编号 0～5，2 在申请前被拒绝，5 在申请后填充失败但仍发布。先画一张两列小表，左边写环序号，右边写对应的业务编号。

## 开始前

复制 [D17 的最小程序](../Day2/README.md) 到今天的 `Program.cs`，保留容量 4 和外层关闭逻辑。生产端的片段只替换外层 `try` 的内容。

写好后，从仓库根目录运行 [FillFailureLab](FillFailureLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week4/Day5/FillFailureLab.csproj
```

## 区分没有拿号和拿号后出错

假设金额转换失败。若还没拿号，可以拒绝。拿过号就不能让后面的人永远等这个空缺。今天即使填写失败，也把已拿到的号交出去，但明确标成“内容不完整”。这与稍后“数据完整，但订单不合规”不同。

1. 给 `OrderEvent` 增加 `public bool Filled;`。在回调开头检查它。为假时记录失败序号并 `return`，不使用金额。为真才累计完整笔数和金额。按 [D18](../Day3/README.md) 保存处理器实例，排空后读取这些数字。先只看下表，尝试自己写生产循环。需要提示时，把下面的片段放进生产端的外层 `try`，保持容量 4。

| 订单编号 | 在哪一步出错 | 生产者的处理 |
| --- | --- | --- |
| 2 | 申请前 | 拒绝，不拿号 |
| 5 | 已经拿号，金额解析失败 | 保留失败标记，交出序号 |
| 其余 | 正常 | 写满字段，最后标记完整 |

<details>
<summary>展开生产循环提示</summary>


```csharp
for (int id = 0; id < 6; id++)
{
    if (id == 2) { Console.WriteLine("拿号前拒绝 2"); continue; }
    using var slot = ring.PublishEvent();
    var order = slot.Event();
    order.Filled = false;
    order.Id = id;
    order.Amount = 0;
    try
    {
        if (id == 5) throw new FormatException("金额错误");
        order.Amount = 100;
        order.Filled = true;
    }
    catch (FormatException ex) { Console.WriteLine(ex.Message); }
}
```

</details>

2. 写出序号 0～4 分别对应的订单号。最后一笔会再次用到第 0 格，为什么每次都要先写 `Filled = false`？
3. 扩到 7 笔，检查最后一笔可以继续处理。另起一轮恢复 6 笔，把编号 5 的错误也改为在拿号前拒绝。比较两轮的拒绝数、发布数和失败数。

**想一想**　若删掉 `order.Filled = false;`，编号 5 会复用哪一笔的格子？即使每次已将 `Amount` 清为 0，处理器还有可能把这笔失败记成完整吗？说出退出 `using` 时实际发生的事。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　六笔原始输入对应 `0→0、1→1、2→3、3→4、4→5`（序号→编号）。拒绝 1、发布 5，其中完整 4、失败 1，完整金额 400 分。增加编号 6 后完整数变为 5。若回到六笔并在申请前拒绝 2 和 5，则只发布 4 笔，填充失败 0。

**参考思路**　编号 5 用序号 4，复用编号 0 所在的第 0 格。上次的 `Filled` 是 `true`，若未清理，这次异常会留下旧标记。退出 `using` 会发布，金额即使为 0 也可能被误记为完整。先清标记、填好再置真，读者也要检查。

</details>

## 本周独立题

**对上两本账**　按[五笔小票](../../Disrupt学习计划.md#五笔小票)顺序发布。编号 12 在申请前被拒绝，13 拿到号后填写失败，其余正常。先写一个包含“编号、是否拿号、序号、处理结果、入账金额”的表，再改今天的代码验证。此时还不做业务校验或计费。

卡住时回看[D19 的发布责任](../Day4/README.md)。

<details>
<summary>独立题作答后再核对</summary>

共尝试 5、拒绝 1、发布 4。序号 0～3 分别对应 10、11、13、14。13 只记失败。完整金额来自 10、11、14，合计 400 分。少一笔发布只能由 12 解释。

</details>

[上一天：申请不等于发布](../Day4/README.md) · [课程目录](../../README.md) · [下一天：找到回绕的那一格](../../Week5/Day1/README.md)
