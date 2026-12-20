# D26 广播和分工

第 6 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-6-周)

[上一天：给等待设预算](../../Week5/Day5/README.md) · [课程目录](../../README.md) · [下一天：最慢的人决定复用](../Day2/README.md)

## 开始前

在 [Program.cs](Program.cs) 中复用[第 17 天](../../Week4/Day2/README.md)的启动与关闭、[第 18 天](../../Week4/Day3/README.md)的记录列表。继续 `Single`，每次只变更处理器的注册或速度。这里的“单”指生产者数量。

从仓库根目录运行 [MulticastLab](MulticastLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week6/Day1/MulticastLab.csproj
```

## 今日实验

订单需要同时进入审计和统计。若两个厨师从同一个盒子里取走订单，每笔只会到一人手里，适合分工。现在要的是每人一份完整记录，这叫**广播**。

1. 把 `Printer` 简化为只向自己的 `Seen` 追加 `order.Id`。在 `Start()` 之前，用下面三行替换原注册，不要复用同一个处理器对象。

```csharp
var audit = new Printer();
var stats = new Printer();
pipeline.HandleEventsWith(audit, stats);
```

2. 发送 0～9，正常排空后分别打印两个列表。用 `SequenceEqual` 核对每份与输入是否相同。不要在运行中从另一个线程枚举列表。
3. 回忆 Channel：把 0～9 放进容量 10 的同一通道，结束写入，轮流用两个变量指向同一个 `Reader` 调用 `TryRead`。两边取出的总数是多少？

**过关**：Disruptor 两个列表各 10 笔、各自按序，业务输入只有 10 笔；同一 Channel 两个读者合计取 10 笔。若审计和统计要分别修改结果，先定义字段归属，不要两边同时给同一字段累加。

**想一想：两个处理器先后打印每个编号，能断定审计总在统计之前吗？**

<details>
<summary>先自己回答，再展开</summary>

不能。并列注册没有规定它们之间的先后。每人只需要看到已发布的事件。要读另一个处理器的输出，必须明确指定依赖。

</details>

[上一天：给等待设预算](../../Week5/Day5/README.md) · [课程目录](../../README.md) · [下一天：最慢的人决定复用](../Day2/README.md)
