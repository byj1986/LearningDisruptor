# D34 记录失败后继续

第 7 周 · 第 4 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-7-周)

[上一天：正常收工](../Day3/README.md) · [课程目录](../../README.md) · [下一天：关闭超时与恢复](../Day5/README.md)

## 开始前

把 [D33 的练习](../Day3/Program.cs)中已跑通的代码复制到今天的 [Program.cs](Program.cs)，保留原项目作为对照。 仍用容量 8、6 笔订单和一个处理器。

从仓库根目录运行 [HandlerFailureLab](HandlerFailureLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week7/Day4/HandlerFailureLab.csproj
```

## 今日实验

第 2 号订单（第三笔）在业务处理中抛错。它不是昨天没发布的订单，也不是业务规则判定的无效订单。今天明确选择“记一次失败，继续后面的订单”，只在没有下游的单处理器中演示。

1. 在 `OnEvent` 的成功累加之前加入 `if (order.Id == 2) throw new FormatException("模拟坏单");`。先准备异常处理器，再运行。保存失败编号的值，不要保存 `order` 引用。
2. 在文件末尾定义 `sealed class Errors : IExceptionHandler<OrderEvent>`，用 IDE 的“实现接口”生成本机版本要求的成员。给类加 `public readonly List<long> Failed = new();`。将**单条事件**的处理成员改成下面的逻辑。启动、关闭、超时、整批等其他异常不要静默吞掉，应记录并作为实验失败上报。

```csharp
public void HandleEventException(Exception ex, long sequence, OrderEvent order)
{
    if (ex is not FormatException) throw new InvalidOperationException("非预期错误", ex);
    Failed.Add(order.Id);
    Console.WriteLine($"序号 {sequence} 失败：{ex.Message}");
}
```

3. 在注册业务处理器之前执行 `var errors = new Errors(); pipeline.SetDefaultExceptionHandler(errors);`。保留昨天的收尾逻辑。运行，检查是否还能处理 3。另跑一次只让最后一笔失败。

**过关**：每轮发布 6、成功 5、失败 1、未完成 0。最后一笔失败时也能收尾。若等待逻辑只在 `Ok == 6` 时才结束，它等的是一个不可能达到的条件。

**想一想：异常处理器正常返回，意味着框架会重试这笔吗？**

<details>
<summary>先自己回答，再展开</summary>

不会。这里处理循环可以推进到后续事件。要重试需另定策略，并考虑重复扣款。多阶段时还要给下游明确的失败标记，不能把推进的序号当作成功。

</details>

[上一天：正常收工](../Day3/README.md) · [课程目录](../../README.md) · [下一天：关闭超时与恢复](../Day5/README.md)
