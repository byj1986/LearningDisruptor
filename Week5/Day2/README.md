# D22 保留值还是保留引用

第 5 周 · 第 2 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-5-周)

[上一天：找到回绕的那一格](../Day1/README.md) · [课程目录](../../README.md) · [下一天：两种批次](../Day3/README.md)

## 开始前

把 [D21 的练习](../Day1/Program.cs)中已跑通的代码复制到今天的 [Program.cs](Program.cs)，保留原项目作为对照。

从仓库根目录运行 [EventSnapshotLab](EventSnapshotLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week5/Day2/EventSnapshotLab.csproj
```

## 今日实验

`OrderEvent` 是类。把它赋给另一个变量，相当于再记一份同一格的地址。若日后还要查订单，应复制自己真正需要的值。

1. 保留昨天的 9 笔。用第 18 天的方法保存处理器变量。在 `Printer` 中建两个列表：`public readonly List<OrderEvent> Refs = new();` 和 `public readonly List<long> Ids = new();`。
2. 回调里依次 `Refs.Add(order);`、`Ids.Add(order.Id);`。等停写并正常排空后，再检查两个列表的第 0、4、8 项。不要在回调之外修改环中对象。
3. 加一个可空的 `string? Note` 字段。故意只给序号 0 写 `"加急"`，观察序号 4，再修成每次赋值 `order.Note = i == 0 ? "加急" : null;`。把两个实验用的错误写法删掉。

**过关**：结束时引用列表这三项指向的 `Id` 都为 108；数值列表仍是 100、104、108。修正后第 4 号不会继承“加急”。若两边都没变，检查是否真的写了超过一圈。

**想一想：以后要把订单交给异步数据库操作，能直接把 order 传过去吗？**

<details>
<summary>先自己回答，再展开</summary>

不能假定异步操作会在回调返回前读完。先复制必要字段，再交给有容量限制的后续流程。若字段本身是可变数组，复制引用仍不够。不要把同步 `OnEvent` 写成 `async void`。

</details>

[上一天：找到回绕的那一格](../Day1/README.md) · [课程目录](../../README.md) · [下一天：两种批次](../Day3/README.md)
