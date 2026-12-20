# D16 先手动处理一笔

第 4 周 · 第 1 天 · 约 45 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-4-周)

[上一天：空满与安全复用](../../Week3/Day5/README.md) · [课程目录](../../README.md) · [下一天：第一次真正发布](../Day2/README.md)

## 开始前

这一周从 [Program.cs](Program.cs) 的空入口开始。项目已引用 Disruptor 6.0.1，先不用翻源码。先写一个能直接调用的方法，再让框架替你调用它。建议把第 17 天的小程序保留一份，后面很多实验都只改其中一处。

从仓库根目录运行 [OrderEventLab](OrderEventLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week4/Day1/OrderEventLab.csproj
```

## 今日实验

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

[上一天：空满与安全复用](../../Week3/Day5/README.md) · [课程目录](../../README.md) · [下一天：第一次真正发布](../Day2/README.md)
