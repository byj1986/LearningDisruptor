# D17 第一次真正发布

第 4 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-4-周)

[上一天：先手动处理一笔](../Day1/README.md) · [课程目录](../../README.md) · [下一天：怎样知道全部处理完](../Day3/README.md)

## 开始前

本项目已引用 Disruptor 6.0.1。用下方完整程序替换今天的空入口，保留昨天的手动调用作为对照。

从仓库根目录运行 [OrderPipeline](OrderPipeline.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week4/Day2/OrderPipeline.csproj
```

## 今日实验

上一课是自己把单子交到处理器手上。现在把 `Printer` 注册给框架，生产者只负责填写和发布。下面是**可独立运行的完整入口**，替换今天的空入口。先跑原样，再逐段解释。

```csharp
using Disruptor;
using Disruptor.Dsl;

var pipeline = new Disruptor<OrderEvent>(
    () => new OrderEvent(), 4, TaskScheduler.Default,
    ProducerType.Single, new BlockingWaitStrategy());
pipeline.HandleEventsWith(new Printer());
var ring = pipeline.Start();
try
{
    using (var slot = ring.PublishEvent())
    {
        slot.Event().Id = 42;
        slot.Event().Amount = 100;
    }
}
finally
{
    try { pipeline.Shutdown(TimeSpan.FromSeconds(5)); }
    catch (TimeoutException) { pipeline.Halt(); throw; }
}

sealed class OrderEvent
{
    public long Id;
    public int Amount;
}

sealed class Printer : IEventHandler<OrderEvent>
{
    public void OnEvent(OrderEvent order, long sequence, bool endOfBatch)
    {
        Console.WriteLine($"序号 {sequence}，订单 {order.Id}，金额 {order.Amount} 分");
    }
}
```

1. **准备**：工厂 `() => new OrderEvent()` 给每格创建独立对象。容量 4 是 2 的幂。使用默认任务调度器，`Single` 承诺只有一个发布者，`BlockingWaitStrategy` 决定消费者没数据时怎么等。
2. **接线并启动**：`HandleEventsWith` 注册处理器；`Start()` 启动处理流程，返回可以写入的环，不是完成任务。现在找出整个程序里哪里还直接调用了 `OnEvent`。
3. **交接**：进入 `using` 取得一格，`Event()` 拿到格子里的对象。退出这对花括号时才发布。分别在括号内最后一行和括号外第一行打印标记，比较它们和回调的顺序。
4. **收尾**：这条生产路径已经停写，`Shutdown` 等积压处理完再请求停止。若超时，`Halt` 请求停机并保留异常，本轮不算成功。今天不要在回调里做外部 I/O 或故意抛错。

**过关**：回调只执行一次，输出仍是 0、42、100，程序自己结束。回调不能先于括号内标记，但可能先于括号外标记。别用 `ReadLine` 留住进程。

**想一想：把 using 改成文件末尾才结束的 `using var slot`，然后在同一作用域先关机会怎样？**

<details>
<summary>先自己回答，再展开</summary>

发布推迟到作用域退出，关机时这笔还没有交给消费者。让发布的花括号尽量短，先退出它，再停止流水线。

</details>

[上一天：先手动处理一笔](../Day1/README.md) · [课程目录](../../README.md) · [下一天：怎样知道全部处理完](../Day3/README.md)
