# 第 9 周｜再用 Channel 做同一件事

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 9 周阅读](../../阅读资料.md#第-9-周)

[D44 一写一读的对照组](#d44-一写一读的对照组) · [D45 先验收再计时](#d45-先验收再计时)

## 开始前

本项目 [Program.cs](Program.cs) 不依赖 Disruptor。把[第 41 天](../Day1/README.md#d41-先有标准答案)的 `Ledger` 和 `Expected` 复制过来，保持一致。目标是核对业务语义，不强行让两种库的 API 看起来相同。

从仓库根目录运行 [ChannelPipeline](ChannelPipeline.csproj)：

```powershell
dotnet run -c Release --project ./Week5/Day2/ChannelPipeline.csproj
```

## D44 一写一读的对照组

第 9 周 · 第 4 天 · 约 90 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-9-周)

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

[上一天](../../Week5/Day1/README.md#d43-把失败也算进结果) · [目录](../../README.md) · [下一天：先验收再计时](#d45-先验收再计时)

## D45 先验收再计时

第 9 周 · 第 5 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-9-周)

如果一边在做两次校验，另一边只是在搬数字，吞吐量没有可比性。今天的交付是一组可以反复运行的输入和判断，不是速度数字。

1. 在两个项目各写一个 `Verify`，输入相同的 `n` 和校验开关。容量固定 8，执行 0、1、8、9、20、1000。核对顺序、有效数、无效数、金额、费用、编号和，记录首个不一致处。
2. 让 Channel 也能表达[第 43 天的失败标记](../Day1/README.md#d43-把失败也算进结果)：给值类型增加 `bool Filled = true` 参数。编号 3 不写入，5 写入 `Filled = false`，读者收下后记一次失败并跳过业务。这里模拟相同业务结局，并不表示 Channel 也有申请后的半成品。
3. 分别从根目录运行两个项目，保存命令和实际输出。然后关掉故障与逐笔日志，把容量统一改为 1024，再用 100000 条全有效输入走一次正确性检查。未通过先回退到 20 条，不进入计时。

**本周过关**：含失败轮两边都是 16 笔有效、160 分费用；大样本两边都是 100000 笔有效，编号和 4999950000、金额 10000000 分、费用 1000000 分。明确写下仍不同的地方：槽位重填与值传递、执行线程和等待方式。

**想一想：既然汇总相同，可以宣布两种方案完全等价吗？**

<details>
<summary>先自己回答，再展开</summary>

只能说明这些输入、一个写者和一个读者、指定业务规则的结果一致。广播、异常恢复、持久化等能力还需要分别讨论。

</details>

[上一天](#d44-一写一读的对照组) · [目录](../../README.md) · [下一天：完成吞吐量](../../Week5/Day3/README.md#d46-完成吞吐量)
