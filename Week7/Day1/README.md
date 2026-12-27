# D31 两个生产者

第 7 周 · 第 1 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-7-周)

[上一天：哪些事可以并行](../../Week6/Day5/README.md) · [课程目录](../../README.md) · [下一天：如何发现重复与丢失](../Day2/README.md)

> **先预测**　门店 1、2 各发本地编号 0、1、2。先写出一种合法的到达顺序，再写一种店内次序有误的顺序。

## 开始前

回到[第 17 天](../../Week4/Day2/README.md)的单处理器，把代码放在 [Program.cs](Program.cs)。本次两个入口同时发布，必须用 `ProducerType.Multi`。先练正常路径，不注入业务异常。

写好后，从仓库根目录运行 [MultiProducerLab](MultiProducerLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week7/Day1/MultiProducerLab.csproj
```

## 给同一个环安排两个写者

两个门店都把当天第一单叫作 0。只看本地编号会误判重复。框架会给每次申请分配环上的序号，但它不知道业务身份。用“门店号和本地号”这一对值辨认订单。下面是一次**可能**的记录。先遮住后两列，试着只靠环序号推出业务身份，看看还缺什么信息。

| 环序号 | 门店 | 店内号 |
| ---: | ---: | ---: |
| 0 | 2 | 0 |
| 1 | 1 | 0 |
| 2 | 2 | 1 |

1. 将构造改为 `ProducerType.Multi`，容量 8。给 `OrderEvent` 加 `public int Store;`，用 `Id` 表示店内号。给 `Printer` 增加 `public readonly List<(long Seq, int Store, long Id)> Seen = new();`，回调执行 `Seen.Add((sequence, order.Store, order.Id));`，不要存事件引用。只由一个处理器写列表。
2. 用下面的代码替换外层 `try` 中的发布。两个任务共享同一个 `ring`。每家店都发三笔。顶级语句可以直接写 `await`，保留 D17 的启动检查。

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

3. 等全部发布者结束后再限时关闭。运行三轮，每轮关闭后打印 `printer.Seen` 里的三列。若每次先看到同一个门店，不要为了得到交替日志而加睡眠。

**想一想**　两个 `Send` 各自只有一条循环，但都写同一个 `ring`。能把构造参数换回 `ProducerType.Single` 吗？判断时应该数循环里有几次调用，还是看谁可能同时申请这个环？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　环序号按 0～5 到达。两店各自的本地号按 0、1、2 到达，跨店先后不限。例如 `1/0、2/0、2/1、1/1、1/2、2/2` 合法，若 `2/1` 先于 `2/0` 就不合法。`店号/本地号` 才是本例的业务身份。

**参考思路**　要看同一个环上有多少条发布路径可能重叠。两家店可能同时申请，因此用 `Multi`。即使某次一家先发完、另一家才开始，也不能据此换成 `Single`。

</details>

[上一天：哪些事可以并行](../../Week6/Day5/README.md) · [课程目录](../../README.md) · [下一天：如何发现重复与丢失](../Day2/README.md)
