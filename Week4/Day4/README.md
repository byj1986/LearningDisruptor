# D19 申请不等于发布

第 4 周 · 第 4 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-4-周)

[上一天：怎样知道全部处理完](../Day3/README.md) · [课程目录](../../README.md) · [下一天：填到一半出错](../Day5/README.md)

## 开始前

把[第一笔完整程序](../Day2/README.md)复制到本项目 [Program.cs](Program.cs)，保留生产者、处理器和关闭逻辑。以下片段都替换外层 `try` 里的发布部分。今天先解决“什么时候可读”。

从仓库根目录运行 [PublishProtocolLab](PublishProtocolLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week4/Day4/PublishProtocolLab.csproj
```

## 今日实验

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

[上一天：怎样知道全部处理完](../Day3/README.md) · [课程目录](../../README.md) · [下一天：填到一半出错](../Day5/README.md)
