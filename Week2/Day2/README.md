# 第 4 周｜拆开发布动作

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 4 周阅读](../../阅读资料.md#第-4-周)

[D19 申请不等于发布](#d19-申请不等于发布) · [D20 填到一半出错](#d20-填到一半出错)

## 开始前

把[第一笔完整程序](../../Week2/Day1/README.md#d17-第一次真正发布)复制到本项目 [Program.cs](Program.cs)，保留生产者、处理器和关闭逻辑。以下片段都替换外层 `try` 里的发布部分。两天分别解决“什么时候可读”和“写坏了怎么办”。

从仓库根目录运行 [PublishProtocolLab](PublishProtocolLab.csproj)：

```powershell
dotnet run -c Release --project ./Week2/Day2/PublishProtocolLab.csproj
```

## D19 申请不等于发布

第 4 周 · 第 4 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-4-周)

上周自己写的 `Put` 把选位置、填内容和增加进度放在一个方法里。Disruptor 允许你先拿号，稍后才交付。用显式写法看看 `using` 帮你做了什么。

```csharp
long s = ring.Next();
try
{
    var order = ring[s];
    order.Id = 42;
    order.Amount = 100;
    Console.WriteLine($"写完 {s}，当前游标 {ring.Cursor}");
}
finally
{
    ring.Publish(s);
}
Console.WriteLine($"交出 {s}，当前游标 {ring.Cursor}");
```

1. 用全新、单生产者的环发一笔。`Next` 返回序号，`ring[s]` 根据序号找到格子，`Publish(s)` 才通知这笔可读。`Cursor` 是这里观察的生产端游标，初值为 -1。
2. 和原来的 `using` 对照，分别标出取得和交出的行。每次只用一种写法。成功拿到的号要交出一次，没拿到号就不能交。
3. 把整个片段放进循环发 6 笔，订单号改成 `42 + i`。不要在拿号之后做网络请求、等待用户输入或再拿一圈的号。

**过关**：首笔填完时 `s = 0` 而游标仍是 -1，发布后为 0；回调只发生在发布后。此处游标的解释针对 `Single`，不是所有模式的保证。

**想一想：为什么 `Next()` 放在 try 外面？**

<details>
<summary>先自己回答，再展开</summary>

只有拿号成功才产生发布责任。若拿号本身失败，根本没有自己的槽位可交。`finally` 解决的是已经拿号后不能遗忘它，不能保证内容完整。

</details>

[上一天](../../Week2/Day1/README.md#d18-怎样知道全部处理完) · [目录](../../README.md) · [下一天：填到一半出错](#d20-填到一半出错)

## D20 填到一半出错

第 4 周 · 第 5 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-4-周)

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

[上一天](#d19-申请不等于发布) · [目录](../../README.md) · [下一天：找到回绕的那一格](../../Week2/Day3/README.md#d21-找到回绕的那一格)
