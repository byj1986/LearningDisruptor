# D11 第一条队列

第 3 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-3-周)

[上一天：先写内容再发布](../../Week2/Day5/README.md) · [课程目录](../../README.md) · [下一天：满了就等](../Day2/README.md)

> **先预测**　容量是 2，依次用 `TryWrite` 写 10、11、12，每笔只试一次，期间没人取。写完再读，读者能拿到哪些编号？

## 开始前

把 [Program.cs](Program.cs) 的入口改为 `private static async Task Main()`，文件最前面加 `using System.Threading.Channels;`。编号就是订单的简化版，先不引入订单类。

写好后，从仓库根目录运行 [ChannelLab](ChannelLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week3/Day1/ChannelLab.csproj
```

## 按顺序取出已接受的订单

[D10](../../Week2/Day5/README.md) 只用一个变量存金额，第二次写就可能盖掉第一次。今天在收银台和厨房之间放一个能同时容纳两笔订单的取单盒。放单的人叫**生产者**，取单的人叫**消费者**。队列先放先取（FIFO）。`Channel<int>` 提供写端和读端。先在一条执行路线上轮流扮演两个人。

```csharp
var box = Channel.CreateBounded<int>(2);
Console.WriteLine(box.Writer.TryWrite(10));
Console.WriteLine(box.Writer.TryWrite(11));
Console.WriteLine(box.Writer.TryWrite(12));
box.Writer.Complete();
await foreach (int id in box.Reader.ReadAllAsync())
    Console.WriteLine($"取出 {id}");
Console.WriteLine("读完");
```

1. 先画两个空格子，手推每次 `TryWrite` 后的内容。它只尝试一次。默认满时模式下，没位置就返回 `false`。
2. 运行，核对第三笔是否出现在读端。容量改为 3，再运行。保持容量 3，把 12 改为 1，观察是不是按数字排序。
3. `Complete()` 表示以后不再写。`await foreach` 会等后续数据，在写端结束且存量读完后退出。把它和“暂时空了”区分开来。再画一条时间线，标出第一次写成功、最后一次写失败、写端关闭和读完四个时刻。

**想一想**　把容量设成 4，让 10、11、12 都成功写入，还留一格。执行 `Complete()` 后、读取前再试 `TryWrite(13)`，会成功吗？原有的三笔还能读吗？指出影响结果的是容量还是写端状态。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　容量 2 时依次为 `True、True、False`，读出 10、11，最后打印“读完”。容量 3 时能读到第三笔，把 12 换成 1 后读出 10、11、1，按写入顺序出队。

**参考思路**　虽然还有一格，写端已经结束，13 写不进去。读端仍能取出先前接受的 10、11、12，取完才结束。若只读空却没人结束写端，`ReadAllAsync()` 还会等待后续数据。

</details>

[上一天：先写内容再发布](../../Week2/Day5/README.md) · [课程目录](../../README.md) · [下一天：满了就等](../Day2/README.md)
