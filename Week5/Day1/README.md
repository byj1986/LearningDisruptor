# D21 找到回绕的那一格

第 5 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-5-周)

[上一天：填到一半出错](../../Week4/Day5/README.md) · [课程目录](../../README.md) · [下一天：保留值还是保留引用](../Day2/README.md)

## 开始前

以[第 17 天的完整程序](../../Week4/Day2/README.md)为底稿，复制到 [Program.cs](Program.cs)。保留容量 4 和单生产者。只在正常完成后检查旧引用，不在另一个线程还在改写时读取它。

从仓库根目录运行 [SequenceWrapLab](SequenceWrapLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week5/Day1/SequenceWrapLab.csproj
```

## 今日实验

环保存的是四个可反复填写的对象，不是所有订单的历史。今天把业务编号、框架序号、数组下标和对象身份分开。

1. 把工厂换成带计数的版本 `() => { created++; return new OrderEvent(); }`，提前定义 `int created = 0;`。在构造后和排空后各打印一次。
2. 用[第 18 天的循环](../../Week4/Day3/README.md)发 9 笔，订单号从 100 开始。回调里打印 `sequence`、`sequence % 4` 和 `order.Id`。先预测序号 0、4、8 的三行。
3. 在 `Printer` 中加 `private OrderEvent? first;`。序号 0 时保存引用，序号 4、8 时只做 `ReferenceEquals(first, order)`。这是验证身份的受控实验，不能把保留槽位引用当业务做法。

**过关**：工厂计数始终是 4；三行的格子都是 0，订单为 100、104、108，两次比较都为真。若所有格子都指向一个对象，检查工厂是否每次都返回同一个实例。

**想一想：想处理一百万笔，需要把环设成一百万格吗？**

<details>
<summary>先自己回答，再展开</summary>

不需要。容量限制的是当前能占用多少位置，不是程序一生能处理几笔。处理器推进，旧格就能再次借出。

</details>

[上一天：填到一半出错](../../Week4/Day5/README.md) · [课程目录](../../README.md) · [下一天：保留值还是保留引用](../Day2/README.md)
