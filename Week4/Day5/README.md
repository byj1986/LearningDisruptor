# D20 填到一半出错

第 4 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-4-周)

[上一天：申请不等于发布](../Day4/README.md) · [课程目录](../../README.md) · [下一天：找到回绕的那一格](../../Week5/Day1/README.md)

## 开始前

复制 [D17 的最小程序](../Day2/README.md) 到今天的 `Program.cs`，保留容量 4 和外层关闭逻辑。生产端的片段只替换外层 `try` 的内容。

从仓库根目录运行 [FillFailureLab](FillFailureLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week4/Day5/FillFailureLab.csproj
```

## 今日实验

假设金额转换失败。若还没拿号，可以拒绝；拿过号就不能让后面的人永远等这个空缺。今天约定：已拿号的失败也交出去，但明确标成“内容不完整”。这与稍后“数据完整，但订单不合规”不同。

1. 给 `OrderEvent` 增加 `public bool Filled;`。在回调开头检查它：为假时只记失败序号并 `return`，不使用金额。将下面片段放进生产端的外层 `try`，保持容量 4。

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

2. 写出序号 0～4 分别对应的订单号。最后一笔会再次用到第 0 格，为什么每次都要先写 `Filled = false`？
3. 扩到 7 笔，检查最后一笔可以继续处理。最后把能提前做的解析移到拿号前，比较两种失败的账。

**本周过关**：原始 6 笔中拒绝 1、发布 5；其中完整 4、填充失败 1，正常金额 400 分。能从空入口重建一个正常发布和关闭的程序，再说出失败时谁负责交出槽位。

**想一想：出现异常时退出 using 会自动回滚吗？**

<details>
<summary>先自己回答，再展开</summary>

不会。这个作用域的释放动作是发布，不是事务回滚。应尽量在申请前完成可能失败的工作；取得后先清旧状态，最后才标记完整，下游也必须检查。

</details>

[上一天：申请不等于发布](../Day4/README.md) · [课程目录](../../README.md) · [下一天：找到回绕的那一格](../../Week5/Day1/README.md)
