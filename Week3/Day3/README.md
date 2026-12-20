# D13 取消与正常完成

第 3 周 · 第 3 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-3-周)

[上一天：满了就等](../Day2/README.md) · [课程目录](../../README.md) · [下一天：序号与下标](../Day4/README.md)

## 开始前

在文件顶部加 `using System.Threading.Channels;`，入口改为 `private static async Task Main()`。第 3 步再复制 [D12 的双角色版本](../Day2/README.md)。

从仓库根目录运行 [ChannelCancellationLab](ChannelCancellationLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week3/Day3/ChannelCancellationLab.csproj
```

## 今日实验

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

[上一天：满了就等](../Day2/README.md) · [课程目录](../../README.md) · [下一天：序号与下标](../Day4/README.md)
