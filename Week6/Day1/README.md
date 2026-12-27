# D26 广播和分工

第 6 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-6-周)

[上一天：给等待设预算](../../Week5/Day5/README.md) · [课程目录](../../README.md) · [下一天：最慢的人决定复用](../Day2/README.md)

> **先预测**　把编号 0～9 交给审计和统计。并列注册两个 Disruptor 处理器时，每人能收到几笔？两人轮流从同一个 Channel 取单时呢？

## 开始前

在 [Program.cs](Program.cs) 中复用[第 17 天](../../Week4/Day2/README.md)的启动与关闭、[第 18 天](../../Week4/Day3/README.md)的记录列表。继续 `Single`，每次只变更处理器的注册或速度。这里的“单”指生产者数量。

写好后，从仓库根目录运行 [MulticastLab](MulticastLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week6/Day1/MulticastLab.csproj
```

## 让审计和统计分别记录订单

订单需要同时进入审计和统计。若两个人从同一条队列取单，每笔只会到一人手里，适合分工。现在要的是每人一份完整记录，这叫**广播**。

1. 保留 `Printer` 的 `Started` 和 `OnStart`，让 `OnEvent` 只向自己的 `Seen` 追加 `order.Id`。用下面三行替换 `Start()` 前创建并注册 `printer` 的代码。

```csharp
var audit = new Printer();
var stats = new Printer();
pipeline.HandleEventsWith(audit, stats);
```

2. 将 D17 检查里的 `printer.Started.Task` 改成 `Task.WhenAll(audit.Started.Task, stats.Started.Task)`，保留限时等待和超时处理。两人就绪后发送 0～9，正常排空后分别打印两个列表。用 `SequenceEqual` 核对每份与输入是否相同。不要在运行中从另一个线程枚举列表。
3. 在文件顶部加 `using System.Threading.Channels;`。另按 [D11](../../Week3/Day1/README.md) 建容量 10 的通道，写入 0～9 并结束写入。定义 `var a = box.Reader;` 和 `var b = box.Reader;`。每轮先用 `a.TryRead(out int first)` 取一笔，再用 `b.TryRead(out int second)` 取一笔，成功时分别记录编号。对比“各自都需要看到这笔”的情形。

**想一想**　假设给两个回调都加上日志，连续几轮都先看到审计打印 7，再看到统计打印 7。统计可以直接读取审计为这笔订单写的结果吗？请从 `pipeline.HandleEventsWith(audit, stats)` 判断两者的先后关系。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　两个 `Seen` 列表各有 10 笔且顺序都是 0～9，业务输入只有 10 笔。同一个 Channel 被两个变量严格轮流读取时各得 5 笔，合计 10 笔。自由竞争时不保证平分。

**参考思路**　并列注册只要求两边都能读到发布的事件，没有规定谁先执行。日志恰好按某种顺序出现不能保证下次也如此。若统计依赖审计结果，要像 [D28](../Day3/README.md) 那样明确声明先后关系。

</details>

[上一天：给等待设预算](../../Week5/Day5/README.md) · [课程目录](../../README.md) · [下一天：最慢的人决定复用](../Day2/README.md)
