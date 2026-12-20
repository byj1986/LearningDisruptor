# D12 满了就等

第 3 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-3-周)

[上一天：第一条队列](../Day1/README.md) · [课程目录](../../README.md) · [下一天：取消与正常完成](../Day3/README.md)

## 开始前

在文件顶部加 `using System.Threading.Channels;`，把 `Main` 改为 `private static async Task Main()`。下面两段是独立实验，分别运行。

从仓库根目录运行 [ChannelBackpressureLab](ChannelBackpressureLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week3/Day2/ChannelBackpressureLab.csproj
```

## 今日实验

把盒子缩成一格。写端比读端快时，下一个写入必须等出空位；下游速度限制上游，这叫**背压**。先不用随机延时，手动决定何时取走第一笔。

```csharp
var box = Channel.CreateBounded<int>(1);
await box.Writer.WriteAsync(10);
var pending = box.Writer.WriteAsync(11);
Console.WriteLine($"第二笔写完了吗？{pending.IsCompleted}");
Console.WriteLine(await box.Reader.ReadAsync());
await pending;
box.Writer.Complete();
Console.WriteLine(await box.Reader.ReadAsync());
```

1. 第二次 `WriteAsync` 先拿到一个可以等待的结果（`ValueTask`，这里仅等待它一次）。读第一笔之前没有人能腾位。若立刻 `await pending`，程序会等谁？
2. 另起一轮，让读者成为一个独立的异步方法。先调用它，再开始写。它遇到空盒时会把控制权交还调用方，无须额外 `Task.Run`。

```csharp
var box = Channel.CreateBounded<int>(1);
async Task<int> ReadSum()
{
    int sum = 0;
    await foreach (int id in box.Reader.ReadAllAsync()) sum += id;
    return sum;
}
Task<int> reader = ReadSum();
try { for (int i = 0; i < 10; i++) await box.Writer.WriteAsync(i); }
finally { box.Writer.TryComplete(); }
Console.WriteLine(await reader);
```

3. 改容量为 4，保持输入不变。把消费者改成返回笔数与总和。先写下预期，再运行。

**过关**：第一轮看到 `False`、10、11；完整轮两种容量都是 10 笔、和 45。循环能退出是因为写者宣布结束，结果可靠是因为最后等了读者。

**想一想：容量从 1 改成 4 是不是让厨房每秒多做三单？**

<details>
<summary>先自己回答，再展开</summary>

只多了三个等待位置，处理每单的时间没变。它可以缓冲短暂高峰，不能一直吸收持续超出的流量。

</details>

[上一天：第一条队列](../Day1/README.md) · [课程目录](../../README.md) · [下一天：取消与正常完成](../Day3/README.md)
