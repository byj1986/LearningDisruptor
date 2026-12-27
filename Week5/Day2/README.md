# D22 保留值还是保留引用

第 5 周 · 第 2 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-5-周)

[上一天：找到回绕的那一格](../Day1/README.md) · [课程目录](../../README.md) · [下一天：两种批次](../Day3/README.md)

> **先预测**　容量 4，依次发布 100～108。第一笔回调时分别保存 `order` 和 `order.Id`。整轮排空后再看，两个记录还都能读出 100 吗？

## 开始前

沿用 [D21](../Day1/README.md) 的四格环，保留发布 9 笔、订单号从 100 开始的条件。准备两列记录，一列留对象，一列只留编号。

写好后，从仓库根目录运行 [EventSnapshotLab](EventSnapshotLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week5/Day2/EventSnapshotLab.csproj
```

## 同一笔订单，保存两种记录

`OrderEvent` 是类。把它赋给另一个变量，相当于再记一份同一格的地址。若日后还要查订单，应复制自己真正需要的值。

1. 保留昨天的 9 笔输入和已注册的 `printer` 实例。在 `Printer` 中增加两个列表，分别为 `public readonly List<OrderEvent> Refs = new();` 和 `public readonly List<long> Ids = new();`。
2. 回调里依次 `Refs.Add(order);`、`Ids.Add(order.Id);`。等停写并正常排空后，再检查两个列表的第 0、4、8 项。不要在回调之外修改环中对象。
3. 给事件加 `public string? Note;`。在发布循环里先试 `if (i == 0) slot.Event().Note = "加急";`，在回调里打印序号 4 的备注。再改成每次都赋值 `slot.Event().Note = i == 0 ? "加急" : null;`。实验后删掉保存槽位引用的代码。

**想一想**　假设序号 0 的回调把 `order` 交给后台保存就返回，后台直到序号 8 处理完才读取 `Id`。数据库可能存下哪个编号？要保存第一笔的编号和金额，应在什么时候复制哪两个值？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　排空后 `Refs[0]`、`Refs[4]`、`Refs[8]` 的 `Id` 都是 108，`Ids` 对应位置仍为 100、104、108。修正后序号 4 读到的 `Note` 为 `null`。

**参考思路**　后台可能读到 108。要在序号 0 的回调返回前把 `order.Id`、`order.Amount` 复制到独立记录，再把记录交给有容量限制的后续流程。可变数组等字段还要复制内容。同步的 `OnEvent` 不要改成 `async void`。

</details>

[上一天：找到回绕的那一格](../Day1/README.md) · [课程目录](../../README.md) · [下一天：两种批次](../Day3/README.md)
