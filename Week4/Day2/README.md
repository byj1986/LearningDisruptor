# D17 第一次真正发布

第 4 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-4-周)

[上一天：先手动处理一笔](../Day1/README.md) · [课程目录](../../README.md) · [下一天：怎样知道全部处理完](../Day3/README.md)

> **先预测**　给发布代码加两条日志，`using` 块内最后打印 A，块结束后马上打印 B。`Printer` 的订单日志可能出现在 A 之前吗？可能出现在 B 之前吗？

## 开始前

本项目已引用 Disruptor 6.0.1。用下方完整程序替换今天的空入口，手动调用只留在昨天的项目里。

写好后，从仓库根目录运行 [OrderPipeline](OrderPipeline.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week4/Day2/OrderPipeline.csproj
```

## 从创建环到关闭流水线

上一课是自己把单子交到处理器手上。现在把 `Printer` 注册给框架，生产者只负责填写和发布。先读这张图，找到生产者和处理器各做什么。再运行下面的完整程序。第一遍只关注 `Id = 42` 这笔订单，第二遍再管启动和关闭。

```text
主流程      创建环 → 注册 → 启动 → 等就绪 → 申请一格 → 填写 → 发布 → 停写并等待排空
处理器                       OnStart 发通知                 ↘ OnEvent 处理 → 报告进度
```

```csharp
using Disruptor;
using Disruptor.Dsl;

var pipeline = new Disruptor<OrderEvent>(
    () => new OrderEvent(), 4, TaskScheduler.Default,
    ProducerType.Single, new BlockingWaitStrategy());
var printer = new Printer();
pipeline.HandleEventsWith(printer);
var ring = pipeline.Start();
if (!printer.Started.Task.Wait(TimeSpan.FromSeconds(5)))
{
    pipeline.Halt();
    throw new TimeoutException("处理器未就绪");
}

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
    public readonly TaskCompletionSource Started =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    public void OnStart() => Started.TrySetResult();

    public void OnEvent(OrderEvent order, long sequence, bool endOfBatch)
    {
        Console.WriteLine($"序号 {sequence}，订单 {order.Id}，金额 {order.Amount} 分");
    }
}
```

1. **准备**　工厂 `() => new OrderEvent()` 给每格创建独立对象。容量 4 是 2 的幂。使用默认任务调度器，`Single` 承诺只有一个发布者，`BlockingWaitStrategy` 决定消费者没数据时怎么等。
2. **接线并启动**　`HandleEventsWith` 注册处理器。`Start()` 启动处理流程，返回可以写入的环。对照 [D16](../Day1/README.md)，今天由框架调用 `OnEvent`。
3. **等处理器就绪**　`OnStart` 是框架启动处理器时调用的方法。这里复用 [D04](../../Week1/Day4/README.md) 的 `TaskCompletionSource` 发通知。主流程用 `Wait` 最多等 5 秒，超时则请求停止并报错。这样即使只发一笔就关机，也能避免处理器还没进入启动回调就被叫停。收到启动通知还不能说明订单已经处理。
4. **交接**　进入 `using` 取得一格，`Event()` 拿到格子里的对象。退出这对花括号时才发布。在 `slot.Event().Amount = 100;` 后加 `Console.WriteLine("A");`，在 `using` 的右花括号之后、仍在 `try` 内加 `Console.WriteLine("B");`。记录三条日志的顺序。
5. **收尾**　这条生产路径已经停写，`Shutdown` 等积压处理完再请求停止。若超时，`Halt` 请求停机并保留异常，本轮不算成功。除演示日志外，今天不要在回调中访问外部服务或故意抛错。

**合上代码自测**　从空白纸写出启动、发布、关闭这三段的顺序，把 `OnStart`、`OnEvent` 放回正确的位置。下次忘记启动代码可以查这里。

**留好底稿**　后文说“沿用 D17”时，复制上面的完整程序。通常只需改 `Start()` 前的注册、外层 `try` 里的发布代码和文件末尾的类型。保留启动后的就绪检查和外层 `finally`，正常排空后要做的核对放在它之后、类型声明之前。

**想一想**　下面两种改法，哪一种能保证先发布再关机？甲在原来的外层 `try` 内写 `using var slot = ring.PublishEvent();`，关机留在 `finally`。乙在同一个代码块里先写 `using var slot = …`，填完就调用 `Shutdown`，之后才退出这个代码块。请分别标出 `slot` 的释放时机。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　原例只收到一次回调，输出序号 0、订单 42、金额 100 分，进程自行结束。加上日志后，可能是 A → 订单 → B，也可能是 A → B → 订单。回调不能早于 A。

**参考思路**　甲在离开 `try` 时释放 `slot` 并发布，随后才进 `finally` 关机。乙要等代码块结束才发布，调用 `Shutdown` 时这一笔还不可读，可能来不及处理。判断顺序时，找到 `using var` 所在的那对花括号即可。

</details>

[上一天：先手动处理一笔](../Day1/README.md) · [课程目录](../../README.md) · [下一天：怎样知道全部处理完](../Day3/README.md)
