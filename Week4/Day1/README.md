# D16 先手动处理一笔

第 4 周 · 第 1 天 · 约 45 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-4-周)

[上一天：空满与安全复用](../../Week3/Day5/README.md) · [课程目录](../../README.md) · [下一天：第一次真正发布](../Day2/README.md)

> **先预测**　把订单 42 传给 `printer.OnEvent(order, 0, true)`，日志里的订单号和序号各是多少？两个数字分别来自哪里？

## 开始前

今天写一次普通方法调用，下一课只改变“谁发起调用”。本周项目已引用 Disruptor 6.0.1，第一次构建时需要还原依赖。

写好后，从仓库根目录运行 [OrderEventLab](OrderEventLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week4/Day1/OrderEventLab.csproj
```

## 直接调用处理器，认清三个参数

**Disruptor** 是进程内让不同执行线程交接一串事件的库。生产者写，处理器读，它们共享固定大小的环形缓冲区。它不把订单写到磁盘。程序退出后，不能靠这个环找回昨天的订单。

回想 D15 的 `Take`。取出编号后，接下来谁来处理金额？先不启动框架。**事件**是一次交接的数据，**处理器**知道收到它要做什么。下面的代码是完整 `Program.cs`，在空文件中写入。这里用 C# 顶级语句，编译器会生成入口，类型定义放在执行语句后面。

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

1. `IEventHandler<OrderEvent>` 约定了框架调用 `OnEvent` 时需要传入哪些参数。现在是你自己传入订单、序号和“是否这一批的最后一条”。先忽略第三个参数，D23 会用到。
2. 在 `sealed class OrderEvent` 之前另建一笔 `Id = 90`、`Amount = 200`，用序号 1 手动调用。为什么序号不必写成 90？
3. 在调用处和方法内分别打印 `Environment.CurrentManagedThreadId`。今天还是同步调用，检查是谁负责 `new` 订单、谁决定执行时机。

**想一想**　保留 `new Printer()` 和 `new OrderEvent`，只注释掉两次 `printer.OnEvent(...)`。控制台还会有订单日志吗？明天由框架调用时，需要把哪个对象交给框架？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　第一笔是序号 0、订单 42、金额 100 分，第二笔是序号 1、订单 90、金额 200 分。调用处与方法内的线程号相同。若入口重复，确认已替换原来的空 `Program` 类。

**参考思路**　今天执行 `OnEvent` 的是 `Main` 中的显式调用，注释后没有订单日志。接口只规定调用方式。明天要注册 `Printer` 实例、启动处理流程并发布事件，框架才会替你调用它。

</details>

[上一天：空满与安全复用](../../Week3/Day5/README.md) · [课程目录](../../README.md) · [下一天：第一次真正发布](../Day2/README.md)
