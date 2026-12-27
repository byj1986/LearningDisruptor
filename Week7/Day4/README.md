# D34 记录失败后继续

第 7 周 · 第 4 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-7-周)

[上一天：正常收工](../Day3/README.md) · [课程目录](../../README.md) · [下一天：关闭超时与恢复](../Day5/README.md)

> **先预测**　编号 0～5 都已发布，编号 2 在回调里抛错。若异常处理器记录它并允许继续，应该收到哪些成功编号？若换成最后一笔抛错呢？

## 开始前

将自己的 [D33 练习](../Day3/README.md)复制到今天的 [Program.cs](Program.cs)，保留启动与关闭通知、容量 8、6 笔订单和一个处理器。

写好后，从仓库根目录运行 [HandlerFailureLab](HandlerFailureLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week7/Day4/HandlerFailureLab.csproj
```

## 区分失败与继续处理

编号 2（第三笔）已经发布且内容完整，这次让它在业务处理中抛错。和 [D20](../../Week4/Day5/README.md) 一样要记失败，但错误发生在消费端。今天明确选择“记一次失败，继续后面的订单”，只在没有下游的单处理器中演示。

1. 在 `OnEvent` 的成功累加之前加入 `if (order.Id == 2) throw new FormatException("模拟坏单");`。先准备异常处理器，再运行。在 `Ok++` 旁用列表保存成功编号，失败编号交给异常处理器。两边都只存 `Id`，不要存 `order` 引用。
2. 在文件末尾定义 `sealed class Errors : IExceptionHandler<OrderEvent>`，可以用 IDE 的“实现接口”生成成员。给类加 `public readonly List<long> Failed = new();`。将**单条事件**的处理成员改成下面的逻辑。另一个同名重载接收 `EventBatch<OrderEvent>`，本轮用不到。它和启动、关闭、超时这三个方法都要实现，遇到非预期异常就上报实验失败，不要静默吞掉。

```csharp
public void HandleEventException(Exception ex, long sequence, OrderEvent order)
{
    if (ex is not FormatException) throw new InvalidOperationException("非预期错误", ex);
    Failed.Add(order.Id);
    Console.WriteLine($"序号 {sequence} 失败：{ex.Message}");
}
```

<details>
<summary>手写接口时，查看其余四个成员</summary>

这个实验只恢复预先指定的单条格式错误。其他异常让本轮明确失败，运行前先检查所有成员已写齐。

```csharp
public void HandleEventException(Exception ex, long sequence, EventBatch<OrderEvent> batch)
    => throw new InvalidOperationException("整批处理失败", ex);
public void HandleOnStartException(Exception ex)
    => throw new InvalidOperationException("启动失败", ex);
public void HandleOnShutdownException(Exception ex)
    => throw new InvalidOperationException("关闭失败", ex);
public void HandleOnTimeoutException(Exception ex, long sequence)
    => throw new InvalidOperationException("超时回调失败", ex);
```

</details>

3. 在注册业务处理器之前执行 `var errors = new Errors(); pipeline.SetDefaultExceptionHandler(errors);`。保留昨天的收尾逻辑。运行，检查是否还能处理 3。再把 `order.Id == 2` 改成 `order.Id == 5` 单独跑一轮。只在收到 `Stopped` 后检查两个列表。

**想一想**　在编号 2 失败的这一轮，日志出现了编号 3，最后消费进度为 5。能否推断编号 2 已自动重试成功？你要查哪两份记录才能判断这笔的结局？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　失败编号为 2 时成功列表是 `0,1,3,4,5`，失败编号为 5 时是 `0,1,2,3,4`。每轮发布 6、成功 5、失败 1、未完成 0。最后一笔失败也能收尾，不能等 `Ok == 6`。

**参考思路**　本例的异常处理器记录失败后返回，消费循环可以继续，框架没有自动重试。编号 2 应出现在 `Failed`，不会出现在成功列表。进度为 5 表示已经处理到该序号。若有下游，还需明确传递失败状态，避免误收费。

</details>

[上一天：正常收工](../Day3/README.md) · [课程目录](../../README.md) · [下一天：关闭超时与恢复](../Day5/README.md)
