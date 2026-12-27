# D12 满了就等

第 3 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-3-周)

[上一天：第一条队列](../Day1/README.md) · [课程目录](../../README.md) · [下一天：取消与正常完成](../Day3/README.md)

> **先预测**　容量为 1，已放入 10，没人取。此时写入 11，立即尝试一次的 `TryWrite` 和允许等空位的 `WriteAsync` 各会怎样？

## 开始前

在文件顶部加 `using System.Threading.Channels;`，把 `Main` 改为 `private static async Task Main()`。下面两段是独立实验，分别运行。

写好后，从仓库根目录运行 [ChannelBackpressureLab](ChannelBackpressureLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week3/Day2/ChannelBackpressureLab.csproj
```

## 让写入停在满盒前

把盒子缩成一格。写端比读端快时，使用 `WriteAsync` 的下一次写入要等到有空位。下游速度限制上游，这叫**背压**。先不用随机延时，手动决定何时取走第一笔。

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

1. 第二次 `WriteAsync` 返回一个可等待的结果（`ValueTask`，这里仅等待它一次）。读第一笔之前没有人能腾位。观察 `pending.IsCompleted`，再标出让它有机会完成的那次读取。
2. 另起一轮，让读者成为一个独立的异步方法。先调用它，再开始写。它遇到空盒时会把控制权交还调用方，和 [D04 等待付款](../../Week1/Day4/README.md) 一样。`try` 里的发送结束或抛错时都会执行 `finally`，用 `TryComplete` 通知读端不会再有新订单。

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

3. 改容量为 4，保持输入不变。让 `ReadSum` 在读到每个编号时递增 `count`，最后返回 `(count, sum)`。返回类型和 `reader` 的类型都改成 `Task<(int count, int sum)>`，两种容量各跑一次。

**想一想**　在第一段代码里，假如把 `await pending;` 移到第一次 `ReadAsync()` 之前，谁能腾出位置？对照第二段代码，说明为什么先调用 `ReadSum()` 可以让写入继续。只在纸上交换顺序。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　第一轮 `TryWrite` 遇满会返回 `false`，片段实际用 `WriteAsync`，输出为 `False`、10、11。第二段原样打印 45。加上笔数后，两种容量都得到 10 笔、和 45。多三个位置可以缓冲短暂高峰，不能保证每秒多处理三笔。

**参考思路**　第一段只有 `Main` 能取走 10。若它先等 11 写完，程序就无法走到读操作。第二段先启动 `ReadSum()`，空盒时它会暂停，有数据时可以继续读取，写者等待期间仍有人腾位。

</details>

[上一天：第一条队列](../Day1/README.md) · [课程目录](../../README.md) · [下一天：取消与正常完成](../Day3/README.md)
