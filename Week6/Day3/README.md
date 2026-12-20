# D28 用依赖保证先后

第 6 周 · 第 3 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-6-周)

[上一天：最慢的人决定复用](../Day2/README.md) · [课程目录](../../README.md) · [下一天：找到真正的完成点](../Day4/README.md)

## 开始前

在 [Program.cs](Program.cs) 用[最小程序](../../Week4/Day2/README.md)的入口，换掉 `Printer`。本实验只接收填充完整的订单。规则见[订单规格](../../Disrupt学习计划.md)：编号能被 10 整除的订单不计费，其余每笔 10 分。

从仓库根目录运行 [SerialPipelineLab](SerialPipelineLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week6/Day3/SerialPipelineLab.csproj
```

## 今日实验

收费需要知道校验结果。仅仅先注册校验器，没有声明依赖，收费器可能读到旧值。`Then` 表示后面的处理器必须等前面的处理器交出相应进度。

1. 给 `OrderEvent` 加 `public bool Valid;` 和 `public int Fee;`。在文件末尾定义下面两个类。生产者每次重新写 `Id` 和 `Amount`，并把 `Valid`、`Fee` 清零。

```csharp
sealed class Check : IEventHandler<OrderEvent>
{
    public void OnEvent(OrderEvent e, long s, bool last)
        => e.Valid = e.Id % 10 != 0;
}

sealed class Charge : IEventHandler<OrderEvent>
{
    public void OnEvent(OrderEvent e, long s, bool last)
    {
        e.Fee = e.Valid ? 10 : 0;
        Console.WriteLine($"{e.Id}: {e.Valid}, {e.Fee}");
    }
}
```

2. 在启动前只注册 `pipeline.HandleEventsWith(new Check()).Then(new Charge());`。发布 0～11，每笔金额 100 分，容量 8。纸上先走一遍编号 2 和 10，它们用同一格。
3. 查最后的日志。让 `Charge` 在无效时直接 `return` 却不重写费用会有什么风险？试着找出哪一行负责防止上圈数据泄漏，最后保留显式写零。

**过关**：0、10 无效，编号 2 收 10 分，编号 10 收 0 分。即使乱序启动了处理线程，单笔依赖仍由注册关系保证。排错时先检查用的是 `Then` 还是并列参数。

**想一想：所有订单都检查完，收费才开始吗？**

<details>
<summary>先自己回答，再展开</summary>

不必。收费只需等所需序号的检查进度已经公布。校验处理后面的订单时，收费可以处理前面的订单，这就是流水线。

</details>

[上一天：最慢的人决定复用](../Day2/README.md) · [课程目录](../../README.md) · [下一天：找到真正的完成点](../Day4/README.md)
