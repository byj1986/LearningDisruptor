# 第 6 周｜校验之后才能算费

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 6 周阅读](../../阅读资料.md#第-6-周)

[D28 用依赖保证先后](#d28-用依赖保证先后) · [D29 找到真正的完成点](#d29-找到真正的完成点)

## 开始前

在 [Program.cs](Program.cs) 用[最小程序](../../Week2/Day1/README.md#d17-第一次真正发布)的入口，换掉 `Printer`。本实验只接收填充完整的订单。规则见[订单规格](../../Disrupt学习计划.md)：编号能被 10 整除的订单不计费，其余每笔 10 分。

从仓库根目录运行 [SerialPipelineLab](SerialPipelineLab.csproj)：

```powershell
dotnet run -c Release --project ./Week3/Day2/SerialPipelineLab.csproj
```

## D28 用依赖保证先后

第 6 周 · 第 3 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-6-周)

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

[上一天](../../Week3/Day1/README.md#d27-最慢的人决定复用) · [目录](../../README.md) · [下一天：找到真正的完成点](#d29-找到真正的完成点)

## D29 找到真正的完成点

第 6 周 · 第 4 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-6-周)

业务希望得到“多少有效、多少无效、实际收了多少”。让最后一个处理器独占统计量，不让主流程边发布边算另一份可能不一致的账。

1. 在昨天两个类后写 `Summary : IEventHandler<OrderEvent>`。只由它修改 `long` 计数。回调里把有效数、无效数分别累加，只有有效才加金额，所有订单都加 `e.Fee`。正确性轮另存编号列表。
2. 保存 `var summary = new Summary();`，在昨天的注册链尾接 `.Then(summary)`。去掉 `Charge` 的逐笔输出。发布 0～19，先看 `Id = 0, 9, 10, 11` 四笔，再核对整批。
3. 在普通 `for` 循环中独立算一份参考结果，不能只读回处理器的字段当期望值。把输入分别改为 0、1、1000 笔，每轮重建处理器。主控正常排空后再比较。

**过关**：20 笔时有效 18、无效 2、有效金额 1800 分、费用 180 分；1000 笔时为 900、100、90000、9000。1 笔输入仅有编号 0，应该正常到达汇总但不收费。少了无效单也算失败。

**想一想：已知校验处理器的序号为 19，可以宣布这 20 笔都已入账吗？**

<details>
<summary>先自己回答，再展开</summary>

还不能。它只证明校验已报告到 19。计费与汇总可能有积压。要看最终阶段是否完成，有错误时还要核对它们的业务结局。

</details>

[上一天](#d28-用依赖保证先后) · [目录](../../README.md) · [下一天：哪些事可以并行](../../Week3/Day3/README.md#d30-哪些事可以并行)
