# D42 合成单处理器版本

第 9 周 · 第 2 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-9-周)

[上一天：先有标准答案](../Day1/README.md) · [课程目录](../../README.md) · [下一天：把失败也算进结果](../Day3/README.md)

## 开始前

把 [D41 的练习](../Day1/Program.cs)中已跑通的代码复制到今天的 [Program.cs](Program.cs)，保留原项目作为对照。 将 `Ledger` 和 `Expected` 保留在本项目中。今天的项目已引用 Disruptor。

从仓库根目录运行 [FullOrderPipeline](FullOrderPipeline.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week9/Day2/FullOrderPipeline.csproj
```

## 今日实验

第 6 周为学习依赖把业务拆成三段。现在要和一个读者的 Channel 做公平比较，把业务收回同一个处理器。两边都只做一次交接、一次 `Ledger.Apply`。

1. 把[第 17 天程序](../../Week4/Day2/README.md)移入 `RunDisruptor`，保留 `Expected` 与 `Ledger`。选择 `Single`、`BlockingWaitStrategy`、容量 8。用下面的类替换 `Printer`，注册时传入本轮独立的 `ledger` 实例。

```csharp
sealed class Sink(Ledger ledger) : IEventHandler<OrderEvent>
{
    public void OnEvent(OrderEvent e, long sequence, bool endOfBatch)
        => ledger.Apply(e.Id, e.Amount);
}
```

2. 发 `0..n-1`，每次写全两个字段。正常排空后返回账本，外层与 `Expected` 比较。正确性轮逐个核对到达顺序，发现差异打印首个编号。先跑 0、1、20，再跑 1000，校验开关各一次。
3. 先故意给编号 9 填 200 分。你的业务应当根据收到的金额累计有效金额，而不是永远加常数 100。观察核对失败，再恢复 100。非正常关闭时不要返回成功结果。

**过关**：正常输入全部与参考版一致；错误金额至少触发有效金额不符。`n = 1000` 时所有编号和为 499500，两种校验模式都相同。把本轮命令、容量、开关写下来。

**想一想：这里为什么不直接拿菱形版去和单读者比较？**

<details>
<summary>先自己回答，再展开</summary>

同时改变了并行阶段数、交接次数和数据传递方式，测到差异很难解释。菱形是一项独立实验，必须明确说明它增加了哪些工作和收益。

</details>

[上一天：先有标准答案](../Day1/README.md) · [课程目录](../../README.md) · [下一天：把失败也算进结果](../Day3/README.md)
