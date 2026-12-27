# D13 取消与正常完成

第 3 周 · 第 3 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-3-周)

[上一天：满了就等](../Day2/README.md) · [课程目录](../../README.md) · [下一天：序号与下标](../Day4/README.md)

> **先预测**　10 已写进容量 1 的通道，11 还在等空位。此时取消写 11 的操作，之后再读，10 会一起消失吗？

## 开始前

在文件顶部加 `using System.Threading.Channels;`，入口改为 `private static async Task Main()`。完成两轮对照后，第 3 步再复制 [D12 的双角色版本](../Day2/README.md)。

写好后，从仓库根目录运行 [ChannelCancellationLab](ChannelCancellationLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week3/Day3/ChannelCancellationLab.csproj
```

## 对照取消、写入成功和正常结束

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
2. 另起一轮，把 `stop.Cancel();` 换成 `Console.WriteLine(await box.Reader.ReadAsync());`，其余不动。把提前取出的那一笔也算上。
3. **进阶练习**　在 D12 的第二段中创建共用的 `CancellationTokenSource`，用 `CancelAfter(TimeSpan.FromSeconds(1))` 设置期限。把同一个 `Token` 传给 `WriteAsync` 和 `ReadAllAsync`。写成功才累计写入数，处理后才累计读取数，计数放在任务外以便取消后检查。写端捕获预期取消并在 `finally` 调用 `TryComplete()`，之后仍要 `await reader` 并捕获读端的预期取消。两端结束后算出 `写入数 - 已处理数`。如果今天只做两轮对照，先记住“取消请求发给谁”，到 D46 给整轮实验加期限前再回来做这一步。

**想一想**　假设 `reader` 正在等新数据，写端既没有写入也没有结束。主流程调用 `await reader.WaitAsync(TimeSpan.FromSeconds(1))` 收到超时异常。此时能否断言 `reader` 已结束？若想读完存量再退出，应由谁做什么？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　受控取消轮打印“取消第二笔”和 10，写成 1、取消 1、读出 1。对照轮依次打印 10、11，两笔都成功。双角色轮可能在期限前正常结束，只有实际收到取消的操作才记为取消。

**参考思路**　超时只结束这次等待。若要读完存量，写者停止新增并调用 `TryComplete()`，主流程再等待 `reader`。若要读者尽早停下，就请求取消读者正在使用的令牌，再观察任务结局，并核算尚未处理的数据。

</details>

[上一天：满了就等](../Day2/README.md) · [课程目录](../../README.md) · [下一天：序号与下标](../Day4/README.md)
