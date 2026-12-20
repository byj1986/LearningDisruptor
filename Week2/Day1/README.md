# 第 4 周｜第一笔 Disruptor 订单

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 4 周阅读](../../阅读资料.md#第-4-周)

[D16 先手动处理一笔](#d16-先手动处理一笔) · [D17 第一次真正发布](#d17-第一次真正发布) · [D18 怎样知道全部处理完](#d18-怎样知道全部处理完)

## 开始前

这一周从 [Program.cs](Program.cs) 的空入口开始。项目已引用 Disruptor 6.0.1，先不用翻源码。先写一个能直接调用的方法，再让框架替你调用它。建议把第 17 天的小程序保留一份，后面很多实验都只改其中一处。

从仓库根目录运行 [OrderPipeline](OrderPipeline.csproj)：

```powershell
dotnet run -c Release --project ./Week2/Day1/OrderPipeline.csproj
```

## D16 先手动处理一笔

第 4 周 · 第 1 天 · 约 45 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-4-周)

**Disruptor** 是进程内让不同执行线程交接一串事件的库。生产者写，处理器读，它们共享固定大小的环形缓冲区。它不把订单写到磁盘。程序退出后，不能靠这个环找回昨天的订单。

先不启动框架。**事件**是一次交接的数据；**处理器**知道收到它要做什么。把下面的完整例子放入本项目空白的 `Program.cs`，替换原来的空 `Program` 类。这里用 C# 顶级语句，编译器会生成入口，类型定义放在执行语句后面。

```csharp
using Disruptor;

var printer = new Printer();
var order = new OrderEvent { Id = 42, Amount = 100 };
printer.OnEvent(order, 0, true);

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

1. `IEventHandler<OrderEvent>` 是一个约定：框架以后会按这个签名调用你的 `OnEvent`。现在是你自己传入订单、序号和“是否这一批的最后一条”。先忽略第三个参数。
2. 再建一笔 `Id = 90`、`Amount = 200`，用序号 1 手动调用。为什么序号不必写成 90？
3. 在调用处和方法内分别打印线程号。今天还是同步调用，检查是谁负责 `new` 订单、谁决定执行时机。

**过关**：能打印序号 0、订单 42、金额 100 分；第二笔序号 1、订单 90。若报入口重复或顶级语句位置错误，检查是否保留了旧 `Program` 类或把执行语句写到了类型后面。

**想一想：实现了接口，处理器就会自动收到事件吗？**

<details>
<summary>先自己回答，再展开</summary>

不会。接口只约定方法形状。还要把处理器注册给一个运行中的 Disruptor，并且真正发布事件。明天去掉手动调用。

</details>

[上一天](../../Week1/Day5/README.md#d15-空满与安全复用) · [目录](../../README.md) · [下一天：第一次真正发布](#d17-第一次真正发布)

## D17 第一次真正发布

第 4 周 · 第 2 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-4-周)

上一课是自己把单子交到处理器手上。现在把 `Printer` 注册给框架，生产者只负责填写和发布。下面是**可独立运行的完整入口**，替换昨天的文件内容。先跑原样，再逐段解释。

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

[上一天](#d16-先手动处理一笔) · [目录](../../README.md) · [下一天：怎样知道全部处理完](#d18-怎样知道全部处理完)

## D18 怎样知道全部处理完

第 4 周 · 第 3 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-4-周)

写完十张订单不等于厨房做完十单。要看处理器实际收到什么。今天仍用上一课的 `Single` 配置，只把一条改为一串。先复制一份原例，避免后续找不到起点。

1. 在 `Start` 前保存处理器变量：`var printer = new Printer();`，用 `pipeline.HandleEventsWith(printer);` 替换原注册行。给 `Printer` 增加 `public readonly List<long> Seen = new();`。
2. 在 `OnEvent` 里执行 `Seen.Add(order.Id);`，不要把 `order` 本身存进去。这个列表只有一个回调线程修改。主流程在本轮正常排空后才读它。
3. 在 `try` 中换成下面的发布循环。把 `const int n = 10;` 放在 `try` 前。每次循环都要退出 `using`，不能先攒满整个环才发布。

```csharp
for (int i = 0; i < n; i++)
{
    using var slot = ring.PublishEvent();
    slot.Event().Id = i;
    slot.Event().Amount = 100;
}
```

4. 在 `finally` 结束之后、类型声明之前检查 `printer.Seen.SequenceEqual(Enumerable.Range(0, n).Select(i => (long)i))`，打印笔数与 `Sum()`。分别从新进程跑 0、1、10 笔。最后把第 5 笔的编号故意写成前一笔，确认检查会失败，再复原。

**过关**：空输入能关机；1 笔时和为 0；10 笔时依次为 0～9，和 45。编号写错时，笔数仍可正确。若环回绕后卡住，检查每次 `using` 的结束位置，及回调是否意外抛错。

**想一想：为什么这次没有给 List 加锁？**

<details>
<summary>先自己回答，再展开</summary>

一个处理器顺序追加，主流程只在没有后续写入时读取。若在发布循环里同时枚举它，这个条件就不再成立。先划清谁在什么阶段拥有数据，再考虑锁。

</details>

[上一天](#d17-第一次真正发布) · [目录](../../README.md) · [下一天：申请不等于发布](../../Week2/Day2/README.md#d19-申请不等于发布)
