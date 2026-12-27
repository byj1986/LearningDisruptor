# D42 合成单处理器版本

第 9 周 · 第 2 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-9-周)

[上一天：先有标准答案](../Day1/README.md) · [课程目录](../../README.md) · [下一天：把失败也算进结果](../Day3/README.md)

> **先预测**　编号 0～19、开启校验，每笔有效单收金额的十分之一。只把编号 9 的金额从 100 分填成 200 分。有效数、编号和、金额、费用中，哪些会与单线程参考结果不同？

## 开始前

复制自己在 [D41](../Day1/README.md) 写的 `Expected` 与 `Ledger`，保留一个入口。本项目已引用 Disruptor。若用普通 `Program` 类，`RunDisruptor` 放在类内、`Main` 外，`OrderEvent` 和 `Sink` 放在类外。

写好后，从仓库根目录运行 [FullOrderPipeline](FullOrderPipeline.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week9/Day2/FullOrderPipeline.csproj
```

## 让一个处理器独占账本

第 6 周为学习依赖把业务拆成三段。现在要和一个读者的 Channel 做公平比较，把业务收回同一个处理器。两边都只做一次交接、一次 `Ledger.Apply`。

1. 把 [D17](../../Week4/Day2/README.md) 的两条 `using` 放到文件顶部，只把创建流水线到关闭的执行语句移入 `static Ledger RunDisruptor(int n, int capacity, bool check, bool recordIds)`。方法内创建 `var ledger = new Ledger(check, recordIds);`，构造环时使用参数 `capacity`。选择 `Single`、`BlockingWaitStrategy`、容量 8。用下面的类替换 `Printer`，把 `new Printer()` 改成 `new Sink(ledger)`，变量仍可叫 `printer`，保留启动检查。

```csharp
sealed class Sink(Ledger ledger) : IEventHandler<OrderEvent>
{
    public readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public void OnStart() => Started.TrySetResult();

    public void OnEvent(OrderEvent e, long sequence, bool endOfBatch)
        => ledger.Apply(e.Id, e.Amount);
}
```

2. 发 `0..n-1`，每次写全两个字段。正常排空后返回账本，外层与 `Expected` 比较。正确性轮逐个核对到达顺序，发现差异打印首个编号。先跑 0、1、20，再跑 1000，校验开关各一次。把 `n` 视为本轮的数量，不要用环容量代替它。
3. 另起一轮，固定 20 笔、开启校验，故意给编号 9 填 200 分。先让 `Expected` 仍按 100 分计算，实际账本按收到的金额计算有效金额和费用。观察核对失败，再恢复 100。非正常关闭时不要返回成功结果。

**想一想**　为什么本轮用一个 `Sink` 完成记账？如果拿 D30 的校验、报价、汇总三阶段去和单读者 Channel 比耗时，除了传递数据的方式，你同时改变了哪些条件？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　正常组四项、编号和与顺序都通过。20 笔错误金额组的有效金额由 1800 变成 1900 分，费用从 180 变为 190 分，编号和仍为 190。`n = 1000` 时两种校验模式的编号和都是 499500。

**参考思路**　三阶段版还改变了处理器数量、交接次数和等待依赖，差异很难归因。先让两边都只有一个写者、一个记账者，每笔完整订单都调用一次相同的 `Apply`。要比较拆分阶段的收益，再单独设计实验。

</details>

[上一天：先有标准答案](../Day1/README.md) · [课程目录](../../README.md) · [下一天：把失败也算进结果](../Day3/README.md)
