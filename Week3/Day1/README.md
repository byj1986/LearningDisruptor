# 第 6 周｜两个处理器看同一笔

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 6 周阅读](../../阅读资料.md#第-6-周)

[D26 广播和分工](#d26-广播和分工) · [D27 最慢的人决定复用](#d27-最慢的人决定复用)

## 开始前

在 [Program.cs](Program.cs) 中复用[第 17 天](../../Week2/Day1/README.md#d17-第一次真正发布)的启动与关闭、[第 18 天](../../Week2/Day1/README.md#d18-怎样知道全部处理完)的记录列表。继续 `Single`，每次只变更处理器的注册或速度。这里的“单”指生产者数量。

从仓库根目录运行 [MulticastLab](MulticastLab.csproj)：

```powershell
dotnet run -c Release --project ./Week3/Day1/MulticastLab.csproj
```

## D26 广播和分工

第 6 周 · 第 1 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-6-周)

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

[上一天](../../Week2/Day5/README.md#d25-给等待设预算) · [目录](../../README.md) · [下一天：最慢的人决定复用](#d27-最慢的人决定复用)

## D27 最慢的人决定复用

第 6 周 · 第 2 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-6-周)

两人共看同一张单，统计看完不代表审计也看完。框架用每个处理器报告的完成序号限制复用，这种保护进度通常叫 **gating sequence**。-1 表示还没完成第 0 笔。

1. 复用[满环实验](../../Week2/Day5/README.md#d24-让环确定地变满)。容量 4，只有审计处理器在第 0 笔暂停；统计处理器不设门。先发 0～3，主流程等 `entered`，不要调用阻塞式的第 5 次申请。
2. 用下面的语句等待快方追上，记录两方进度。若 `caughtUp` 为假，本轮没有得到想要的观察窗口，先放行再排查。不要直接读还在写入的 `Seen.Count`。

```csharp
bool caughtUp = SpinWait.SpinUntil(
    () => pipeline.GetSequenceValueFor(stats) == 3, TimeSpan.FromSeconds(2));
Console.WriteLine($"审计 {pipeline.GetSequenceValueFor(audit)}，统计 {pipeline.GetSequenceValueFor(stats)}");
```

3. 在这个窗口尝试一次 `ring.TryNext`，成功也必须填写并发布。`finally` 先放行再关机。新起一轮，不暂停审计；等两边都到 3 后再试同一笔。

**过关**：第一轮审计 -1、统计 3，仍然拿不到第 5 格；第二轮拿得到序号 4，两边最终各 5 笔。若快方也停在 -1，检查是否把两人串联了、是否共用了同一扇门。

**想一想：审计只需要三个字段，能异步慢慢处理吗？**

<details>
<summary>先自己回答，再展开</summary>

可以先复制三个字段，再交给另一个有界通道。但要重新回答通道满了怎么办、退出时谁等审计落地、允许丢失吗。提早归还格子不代表审计已经完成。

</details>

[上一天](#d26-广播和分工) · [目录](../../README.md) · [下一天：用依赖保证先后](../../Week3/Day2/README.md#d28-用依赖保证先后)
