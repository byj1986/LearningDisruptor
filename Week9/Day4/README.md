# D44 一写一读的对照组

第 9 周 · 第 4 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-9-周)

[上一天：把失败也算进结果](../Day3/README.md) · [课程目录](../../README.md) · [下一天：先验收再计时](../Day5/README.md)

## 开始前

本项目 [Program.cs](Program.cs) 不依赖 Disruptor。把[第 41 天](../Day1/README.md)的 `Ledger` 和 `Expected` 复制过来，保持一致。目标是核对业务语义，不强行让两种库的 API 看起来相同。

从仓库根目录运行 [ChannelPipeline](ChannelPipeline.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week9/Day4/ChannelPipeline.csproj
```

## 今日实验

在环里是借一个可重填对象，在 Channel 里可以传一份小的值。设定一个写者、一个读者、满时等空位，消费端依然独占账本。

1. 在文件顶部加 `using System.Threading.Channels;`，在类型定义区加 `readonly record struct Order(long Id, int Amount);`。把下面方法接到入口，用 `await` 等待它，再检查账本。这里假设 `Apply` 正常返回。

```csharp
static async Task RunChannel(int n, int capacity, Ledger ledger)
{
    var box = Channel.CreateBounded<Order>(new BoundedChannelOptions(capacity)
    {
        SingleWriter = true, SingleReader = true,
        FullMode = BoundedChannelFullMode.Wait,
        AllowSynchronousContinuations = false
    });
    async Task Consume()
    {
        await foreach (var item in box.Reader.ReadAllAsync())
            ledger.Apply(item.Id, item.Amount);
    }
    Task reader = Consume();
    try
    {
        for (int i = 0; i < n; i++)
            await box.Writer.WriteAsync(new Order(i, 100));
    }
    finally { box.Writer.TryComplete(); }
    await reader;
}
```

2. 使用容量 8，运行 0、1、20、1000，两种规则都做。核对每个编号与 `Expected`。`SingleReader` 和 `SingleWriter` 是给库的使用承诺，不是替你阻止其他调用者的锁。
3. 再用容量 1 验证结果不变。若想注入读取异常，先给写端加可取消等待，让读者在故障时取消写者并上报；主控无论哪端失败都必须观察另一端。不要直接在正常版里抛错，写者可能一直在等空位。

**过关**：与 Disruptor 正常版所有结果相同，空输入能关机。读者在写者之前启动，最后要等读者，而不只是 `TryComplete()`。

**想一想：`new Order(...)` 意味着每笔一定分配一个堆对象吗？**

<details>
<summary>先自己回答，再展开</summary>

这里 `Order` 是值类型，传值不等于每笔必须单独分配一个对象。异步运行时和通道内部仍可能有分配，实际要看测量。

</details>

[上一天：把失败也算进结果](../Day3/README.md) · [课程目录](../../README.md) · [下一天：先验收再计时](../Day5/README.md)
