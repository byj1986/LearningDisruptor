# D19 申请不等于发布

第 4 周 · 第 4 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-4-周)

[上一天：怎样知道全部处理完](../Day3/README.md) · [课程目录](../../README.md) · [下一天：填到一半出错](../Day5/README.md)

> **先预测**　全新的单生产者环刚申请了第一个序号，订单已经填完，但还没执行 `ring.Publish(s)`。此时 `s` 和 `ring.Cursor` 会一样吗？

## 开始前

沿用 [D17](../Day2/README.md) 的启动、处理器和关闭逻辑。先不看下面的片段，在纸上把 `using` 做的事拆成拿号、填写、交出三个动作，再替换外层 `try` 内的发布代码。

写好后，从仓库根目录运行 [PublishProtocolLab](PublishProtocolLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week4/Day4/PublishProtocolLab.csproj
```

## 把一次交接拆成申请、填写、发布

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
3. 另起一轮，把整个片段放进 `for (int i = 0; i < 6; i++)` 的循环体发 6 笔，订单号改成 `42 + i`。不要在拿号之后做网络请求、等待用户输入或再拿一圈的号。

**想一想**　在 `long s = ring.Next();` 和 `ring.Publish(s);` 之间，如果填写金额时抛出异常，`finally` 还会执行吗？分别说明“还没有拿到序号”和“已经拿到序号”的发布责任。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　单生产者首笔 `s = 0`，发布前 `Cursor = -1`，发布后为 0。六笔新一轮的序号为 0～5，订单为 42～47。发布后回调和“交出”日志的相对顺序不固定。多生产者的游标含义见 [D38](../../Week8/Day3/README.md)。

**参考思路**　`Next()` 在 `try` 之前，申请没有成功就没有可发布的序号。拿到序号后进入 `try`，即使填写抛错，`finally` 仍会发布这个序号。它保证交出一次，却无法保证内容完整。下一课用 `Filled` 告诉读者能否使用这笔数据。

</details>

[上一天：怎样知道全部处理完](../Day3/README.md) · [课程目录](../../README.md) · [下一天：填到一半出错](../Day5/README.md)
