# D31 两个生产者

第 7 周 · 第 1 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-7-周)

[上一天：哪些事可以并行](../../Week6/Day5/README.md) · [课程目录](../../README.md) · [下一天：如何发现重复与丢失](../Day2/README.md)

## 开始前

回到[第 17 天](../../Week4/Day2/README.md)的单处理器，把代码放在 [Program.cs](Program.cs)。本次两个入口同时发布，必须用 `ProducerType.Multi`。先练正常路径，不注入业务异常。

从仓库根目录运行 [MultiProducerLab](MultiProducerLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week7/Day1/MultiProducerLab.csproj
```

## 今日实验

两个门店都把当天第一单叫作 0。只看本地编号会误判重复。框架会给每次申请分配环上的序号，但它不知道业务身份。用“门店号和本地号”这一对值辨认订单。

1. 将构造改为 `ProducerType.Multi`，容量 8。加 `public int Store;`，用 `Id` 表示店内号。回调记录值元组 `(sequence, order.Store, order.Id)`，不要存事件引用。只由一个处理器写列表。
2. 用下面的代码替换外层 `try` 中的发布。两个任务共享同一个 `ring`。先手写三笔，观察两个门店怎样穿插。

```csharp
void Send(int store)
{
    for (int i = 0; i < 3; i++)
    {
        using var slot = ring.PublishEvent();
        var e = slot.Event();
        e.Store = store;
        e.Id = i;
        e.Amount = 100;
    }
}
await Task.WhenAll(Task.Run(() => Send(1)), Task.Run(() => Send(2)));
```

3. 等全部发布者结束后再限时关闭。运行三轮，标记每笔的门店和环序号。若每次先看到同一个门店，不要为了得到交替日志而加睡眠。

**过关**：环序号依次 0～5，两个门店各有 0、1、2。跨门店谁先不作要求。同一门店只有一条顺序发布路径。本轮只有 6 笔，小于容量；扩大时要考虑发布者也可能等待。

**想一想：给两个任务各用一个 Single 配置、都写同一个环行不行？**

<details>
<summary>先自己回答，再展开</summary>

不行。模式是整个环的协调方式。两个调用方能重叠申请，就需要多生产者协调。不能靠这轮恰好没冲突来证明单生产者模式安全。

</details>

[上一天：哪些事可以并行](../../Week6/Day5/README.md) · [课程目录](../../README.md) · [下一天：如何发现重复与丢失](../Day2/README.md)
