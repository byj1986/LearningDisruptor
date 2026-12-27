# D44 一写一读的对照组

第 9 周 · 第 4 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-9-周)

[上一天：把失败也算进结果](../Day3/README.md) · [课程目录](../../README.md) · [下一天：先验收再计时](../Day5/README.md)

> **先预测**　按序输入 0～19、开启校验，通道满时等待。只把容量从 8 改为 1。写者可能更常等待，账本四项和编号顺序会变吗？

## 开始前

本项目 [Program.cs](Program.cs) 不依赖 Disruptor。把[第 41 天](../Day1/README.md)的 `Ledger` 和 `Expected` 复制过来，保持一致。目标是核对业务语义，不强行让两种库的 API 看起来相同。

写好后，从仓库根目录运行 [ChannelPipeline](ChannelPipeline.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week9/Day4/ChannelPipeline.csproj
```

## 换成有界通道，保留同一个账本

在环里是借一个可重填对象，在 Channel 里可以传一份小的值。设定一个写者、一个读者、满时等空位，消费端依然独占账本。

先根据 [D12](../../Week3/Day2/README.md) 默写“启动读者 → 写完宣布结束 → 等待读者”，然后再加上订单类型和参数，对照下方版本查漏。

1. 在文件顶部加 `using System.Threading.Channels;`，在类型定义区加 `readonly record struct Order(long Id, int Amount);`。把入口改为 `private static async Task Main()`。将下面方法放在 `Program` 类内、`Main` 外。每轮在 `Main` 创建 `var ledger = new Ledger(check, true);`，调用 `await RunChannel(n, capacity, ledger);` 后再检查账本。若沿用顶级语句，直接 `await` 即可。这里假设 `Apply` 正常返回。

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

2. 使用容量 8，运行 0、1、20、1000，两种规则都做。用 `Expected` 核对四项汇总，另用 `0..n-1` 的期望顺序核对 `Ids` 和 `IdSum`。`SingleReader` 和 `SingleWriter` 是给库的使用承诺，不是替你阻止其他调用者的锁。
3. 再用容量 1 验证结果不变。若想注入读取异常，先给写端加可取消等待，让读者在故障时取消写者并上报。主控无论哪端失败都必须观察另一端。不要直接在正常版里抛错，写者可能一直在等空位。

**想一想**　若删掉 `await reader;`，等 `TryComplete()` 返回就读取 `ledger.Fee`，为什么最后几笔费用可能还没算进去？请指出控制写端结束、确认读端结束的两句代码。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　容量 8 和 1 的结果都应与 D42 正常轮一致。20 笔开启校验时为 `(18, 2, 1800, 180)`，编号依次为 0～19。空输入也能结束，不需要最后一笔来唤醒主流程。

**参考思路**　`box.Writer.TryComplete()` 关闭写端，已经接受的订单可能还在通道里，也可能刚被取走尚未记账。`await reader` 正常返回，才表示消费循环已跑完。这里 `Order` 是值类型，`new Order(...)` 也不能单独证明每笔都有堆分配。

</details>

[上一天：把失败也算进结果](../Day3/README.md) · [课程目录](../../README.md) · [下一天：先验收再计时](../Day5/README.md)
