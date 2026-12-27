# D28 用依赖保证先后

第 6 周 · 第 3 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-6-周)

[上一天：最慢的人决定复用](../Day2/README.md) · [课程目录](../../README.md) · [下一天：找到真正的完成点](../Day4/README.md)

> **先预测**　容量 8，编号 2 和 10 共用一个格子。金额都是 100 分，编号能被 10 整除就不收费，其余按金额的十分之一收费。`Charge` 处理完这两笔时，`Valid` 和 `Fee` 各应是什么值？

## 开始前

在 [Program.cs](Program.cs) 用[最小程序](../../Week4/Day2/README.md)的入口，换掉 `Printer`。本实验只接收填充完整的订单。本轮使用[订单规格](../../Disrupt学习计划.md#订单规格)中的业务校验模式。

写好后，从仓库根目录运行 [SerialPipelineLab](SerialPipelineLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week6/Day3/SerialPipelineLab.csproj
```

## 先校验，再决定费用

收费需要知道校验结果。仅仅先注册校验器，没有声明依赖，收费器可能读到旧值。`Then` 表示后面的处理器必须等前面的处理器交出相应进度。

1. 试着先用一句话说明 `Charge` 需要 `Check` 提供什么。给 `OrderEvent` 加 `public bool Valid;` 和 `public int Fee;`。在文件末尾定义下面两个类。生产者每次重新写 `Id` 和 `Amount`，并设 `Valid = false`、`Fee = 0`。

```csharp
sealed class Check : IEventHandler<OrderEvent>
{
    public readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public void OnStart() => Started.TrySetResult();
    public void OnEvent(OrderEvent e, long s, bool last)
        => e.Valid = e.Id % 10 != 0;
}

sealed class Charge : IEventHandler<OrderEvent>
{
    public readonly TaskCompletionSource Started = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public void OnStart() => Started.TrySetResult();
    public void OnEvent(OrderEvent e, long s, bool last)
    {
        e.Fee = e.Valid ? e.Amount / 10 : 0;
        Console.WriteLine($"{e.Id}: {e.Valid}, {e.Fee}");
    }
}
```

2. 在启动前创建 `var check = new Check();` 和 `var charge = new Charge();`，用 `pipeline.HandleEventsWith(check).Then(charge);` 注册。把 D17 就绪检查的 `printer.Started.Task` 换为 `Task.WhenAll(check.Started.Task, charge.Started.Task)`。沿用 [D18 的发布循环](../../Week4/Day3/README.md)，发布 0～11，每笔金额 100 分，容量 8。纸上先走一遍编号 2 和 10，它们用同一格。
3. 找出编号 2 和 10 的日志。纸上分两轮推演 `Charge` 在无效时直接 `return` 的情况。第一轮生产者仍清零 `Fee`，第二轮生产者也漏掉清零。哪一轮可能继承旧费用？实际代码保留显式写零。

**想一想**　如果 `Check` 已经报告完成到序号 3，`Charge` 是否必须等到 `Check` 检查完全部 12 笔才能开始？它现在最多能处理到哪个序号？若两者改成并列注册，又会失去哪项保证？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　编号 2 是 `true`、10 分，编号 10 是 `false`、0 分，编号 0 也无效。若生产者每笔都清零，收费器提前返回也不会继承旧费用。两处都漏写时，编号 10 才可能沿用编号 2 的 10 分。

**参考思路**　`Charge` 可以先处理到序号 3，校验器同时可继续处理后续订单。这里的依赖要求校验器已处理并公布相应进度，无效订单也会推进。并列注册后，收费器可能在本笔校验完成前就读到 `Valid`。

</details>

[上一天：最慢的人决定复用](../Day2/README.md) · [课程目录](../../README.md) · [下一天：找到真正的完成点](../Day4/README.md)
