# 第 3 周｜用有界队列交接订单

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 3 周阅读](../../阅读资料.md#第-3-周)

[D11 第一条队列](#d11-第一条队列) · [D12 满了就等](#d12-满了就等) · [D13 取消与正常完成](#d13-取消与正常完成)

## 开始前

把 [Program.cs](Program.cs) 的入口改为 `private static async Task Main()`，文件最前面加 `using System.Threading.Channels;`。三天都用这个项目。编号就是订单的简化版，先不引入订单类。

从仓库根目录运行 [ChannelLab](ChannelLab.csproj)：

```powershell
dotnet run -c Release --project ./Week1/Day4/ChannelLab.csproj
```

## D11 第一条队列

第 3 周 · 第 1 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-3-周)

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

[上一天](../../Week1/Day3/README.md#d10-先写内容再发布) · [目录](../../README.md) · [下一天：满了就等](#d12-满了就等)

## D12 满了就等

第 3 周 · 第 2 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-3-周)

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

[上一天](#d11-第一条队列) · [目录](../../README.md) · [下一天：取消与正常完成](#d13-取消与正常完成)

## D13 取消与正常完成

第 3 周 · 第 3 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-3-周)

昨天是“今天收工，剩下的做完”。取消则是“请停止目前的操作”。`CancellationTokenSource` 发出请求，`Token` 交给愿意响应的操作。取消不会撤回已经成功写入的订单。

```csharp
using var stop = new CancellationTokenSource();
var box = Channel.CreateBounded<int>(1);
await box.Writer.WriteAsync(10);
var pending = box.Writer.WriteAsync(11, stop.Token);
stop.Cancel();
try { await pending; }
catch (OperationCanceledException) when (stop.IsCancellationRequested)
{
    Console.WriteLine("取消第二笔");
}
finally { box.Writer.TryComplete(); }
await foreach (var id in box.Reader.ReadAllAsync()) Console.WriteLine(id);
```

1. 这次读者在取消后才来，为什么第二笔一定要等？看看读端最后收到了谁。不要把已取消的令牌交给负责清空存量的读者。
2. 做正常对照：把 `stop.Cancel();` 换成 `Console.WriteLine(await box.Reader.ReadAsync());`，其余不动。把提前取出的那一笔也算上。
3. 给昨天的双角色版本加一个共同的停止令牌。用 `CancelAfter` 作实验期限，传给写操作和 `ReadAllAsync`；捕获预期取消，写端仍在 `finally` 结束，观察读任务结局。若两端都取消，单独记录未处理数。

**过关**：受控取消轮输入 2、写成 1、取消 1、读出 1；正常轮写成 2、读出 2。双角色轮的实际笔数可以变，不能把取消当成功。

**想一想：`await reader.WaitAsync(超时时间)` 超时与取消 reader 是一回事吗？**

<details>
<summary>先自己回答，再展开</summary>

前者只结束这次等待。要停下读者，得向读者使用的令牌发请求，再观察它是否真的结束。若它从未检查令牌，可能还在运行。

</details>

[上一天](#d12-满了就等) · [目录](../../README.md) · [下一天：序号与下标](../../Week1/Day5/README.md#d14-序号与下标)
