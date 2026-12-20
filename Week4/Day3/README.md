# D18 怎样知道全部处理完

第 4 周 · 第 3 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-4-周)

[上一天：第一次真正发布](../Day2/README.md) · [课程目录](../../README.md) · [下一天：申请不等于发布](../Day4/README.md)

## 开始前

把 [D17 的练习](../Day2/Program.cs)中已跑通的代码复制到今天的 [Program.cs](Program.cs)，保留原项目作为对照。

从仓库根目录运行 [ConsumptionCheckLab](ConsumptionCheckLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week4/Day3/ConsumptionCheckLab.csproj
```

## 今日实验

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

[上一天：第一次真正发布](../Day2/README.md) · [课程目录](../../README.md) · [下一天：申请不等于发布](../Day4/README.md)
