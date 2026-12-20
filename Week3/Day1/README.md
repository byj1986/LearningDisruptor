# D11 第一条队列

第 3 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-3-周)

[上一天：先写内容再发布](../../Week2/Day5/README.md) · [课程目录](../../README.md) · [下一天：满了就等](../Day2/README.md)

## 开始前

把 [Program.cs](Program.cs) 的入口改为 `private static async Task Main()`，文件最前面加 `using System.Threading.Channels;`。编号就是订单的简化版，先不引入订单类。

从仓库根目录运行 [ChannelLab](ChannelLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week3/Day1/ChannelLab.csproj
```

## 今日实验

想象收银台和厨房之间有一个取单盒。放单的人叫**生产者**，取单的人叫**消费者**。队列先放先取（FIFO）。`Channel<int>` 提供写端和读端。先在一条执行路线上轮流扮演两个人。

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

1. 用两个空格子手推每次 `TryWrite` 后的内容。它只尝试一次。默认满时模式下，没位置就返回 `false`。
2. 运行，核对第三笔是否出现在读端。容量改为 3，再运行。把 12 改为 1，观察是不是按数字排序。
3. `Complete()` 表示以后不再写。`await foreach` 会等后续数据，在写端结束且存量读完后退出。把它和“暂时空了”区分开来。

**过关**：容量 2 时 `True、True、False`，接着取出 10、11，最后读完。容量 3 能读到第 3 笔。若没有“读完”，先检查写端有没有宣布结束。

**想一想：已经 Complete，为什么还能读出 10？**

<details>
<summary>先自己回答，再展开</summary>

关闭的是新增入口，已被接受的项仍在。取出也不等于做完业务，厨房拿到单之后还要做菜。

</details>

[上一天：先写内容再发布](../../Week2/Day5/README.md) · [课程目录](../../README.md) · [下一天：满了就等](../Day2/README.md)
