# D21 找到回绕的那一格

第 5 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-5-周)

[上一天：填到一半出错](../../Week4/Day5/README.md) · [课程目录](../../README.md) · [下一天：保留值还是保留引用](../Day2/README.md)

> **先预测**　容量 4，依次发布订单 100～108。先写出序号 0、4、8 对应的下标、业务编号，再猜这三次用的是几个对象。

## 开始前

以[第 17 天的完整程序](../../Week4/Day2/README.md)为底稿，复制到 [Program.cs](Program.cs)。保留容量 4 和单生产者。回调中只比较对象身份，不用旧引用读取可能被改写的字段。

写好后，从仓库根目录运行 [SequenceWrapLab](SequenceWrapLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week5/Day1/SequenceWrapLab.csproj
```

## 追踪第 0 格的三次使用

环保存的是四个可反复填写的对象，不是所有订单的历史。今天把业务编号、框架序号、数组下标和对象身份分开。

1. 把工厂换成带计数的版本 `() => { created++; return new OrderEvent(); }`，提前定义 `int created = 0;`。在构造后和排空后各打印一次。
2. 用[第 18 天的循环](../../Week4/Day3/README.md)发 9 笔，设 `const int n = 9;`，每次写 `slot.Event().Id = 100 + i;`。回调里打印 `sequence`、`sequence % 4` 和 `order.Id`。先预测序号 0、4、8 的三行。每行都记成“业务编号 → 框架序号 → 格子下标”，这三个数各有不同的含义。
3. 在 `Printer` 中加 `private OrderEvent? first;`。序号 0 时保存引用，序号 4、8 时只做 `ReferenceEquals(first, order)`。这是验证身份的受控实验，不能把保留槽位引用当业务做法。

**想一想**　如果改成连续发布 100 万笔，仍用容量 4，工厂总共要创建多少个事件对象？当处理器连序号 0 都还没完成时，生产者能立刻写序号 4 吗？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　构造后和排空后工厂调用数都是 4。序号 0、4、8 对应的下标都是 0，订单号是 100、104、108。后两次 `ReferenceEquals` 都为真。若所有格子共用同一个对象，检查工厂有没有每次都 `new`。

**参考思路**　工厂仍只创建 4 个事件对象。序号 4 要用第 0 格，得等处理器报告已经用完序号 0。容量限制能同时占用的格数，旧格可反复使用，因此总处理量可以远大于容量。

</details>

[上一天：填到一半出错](../../Week4/Day5/README.md) · [课程目录](../../README.md) · [下一天：保留值还是保留引用](../Day2/README.md)
