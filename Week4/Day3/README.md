# D18 怎样知道全部处理完

第 4 周 · 第 3 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-4-周)

[上一天：第一次真正发布](../Day2/README.md) · [课程目录](../../README.md) · [下一天：申请不等于发布](../Day4/README.md)

> **先预测**　计划按顺序发布 0～9，却把编号 4 写成了 3。分别检查总笔数、所有编号的和、逐个编号的到达顺序，哪一项还会通过？

## 开始前

从 [D17 的完整程序](../Day2/README.md) 开始，保留就绪检查和关闭逻辑。去掉临时的 A、B 日志。

写好后，从仓库根目录运行 [ConsumptionCheckLab](ConsumptionCheckLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week4/Day3/ConsumptionCheckLab.csproj
```

## 让检查程序主动发现一笔错单

写完十张订单不等于厨房做完十单。要看处理器实际收到什么。今天仍用上一课的 `Single` 配置，只把一条改为一串。`Seen` 中只保存编号，稍后用它核对到达顺序。

1. 保留 D17 的 `printer` 变量、注册语句和 `Started` 检查。给 `Printer` 增加 `public readonly List<long> Seen = new();`。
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

4. 在 `finally` 结束之后、类型声明之前打印 `printer.Seen.Count`、`printer.Seen.Sum()` 和 `printer.Seen.SequenceEqual(Enumerable.Range(0, n).Select(i => (long)i))`。最后一项逐个比较实际编号和预期的 0 到 `n - 1`，还会比较长度。分别从新进程跑 0、1、10 笔。先证明正确输入会通过，再在 `n = 10` 时把赋值改为 `slot.Event().Id = i == 4 ? 3 : i;`，确认检查会失败，再复原。

**想一想**　为什么 `OnEvent` 可以用普通的 `List<long>` 记录 `Seen`？如果把 `printer.Seen.Sum()` 从正常排空后挪进发布循环，哪两个操作可能同时访问列表？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　0 笔时列表为空，1 笔时只有 0，两轮的和都是 0。10 笔正常轮的和为 45，顺序匹配。把 4 换成 3 后仍有 10 笔，和变为 44，顺序检查在下标 4 失败。

**参考思路**　只有一个处理器追加数据，主流程等它处理完所有发布项才读列表。把求和提前，枚举就可能和 `Seen.Add` 同时发生。要观察运行中的进度，后面会用框架提供的进度值。

</details>

[上一天：第一次真正发布](../Day2/README.md) · [课程目录](../../README.md) · [下一天：申请不等于发布](../Day4/README.md)
