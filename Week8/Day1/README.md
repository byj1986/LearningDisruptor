# D36 从工厂追到格子

第 8 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-8-周)

[上一天：关闭超时与恢复](../../Week7/Day5/README.md) · [课程目录](../../README.md) · [下一天：复用前的检查](../Day2/README.md)

> **先预测**　容量 4，刚构造好环，尚未 `Start`，也没发布过订单。此时工厂调用次数是 0 还是 4？哪一个测量点能区分提前创建和第一次访问才创建？

## 开始前

本周边做实验边读 [6.0.1 对应源码](../../阅读资料.md#源码版本)。先复现实验，再按“源码定位”中的方法名搜索。阅读顺序是先看输入参数，再找改变状态的位置，最后回到调用方。看不懂指针优化、泛型参数或内存布局时可以跳过。每次只留下一个“观察、方法名、解释”的笔记。

写好后，从仓库根目录运行 [RingBufferInternalsLab](RingBufferInternalsLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week8/Day1/RingBufferInternalsLab.csproj
```

## 在三个时刻统计工厂调用

第 21 天，发 9 笔却只建了 4 个对象。假设工厂可能在构造环时就填好所有格子，也可能在首次访问每一格时才创建对象。在哪个时间点数一次就能区分？

1. 在 [Program.cs](Program.cs) 复用[工厂计数实验](../../Week5/Day1/README.md)。分别在构造前、构造后但未启动、排空后记次数。把容量从 4 改到 8，下标计算也改用新容量，再试一遍，始终发布 9 笔。
2. 沿下面的前两个入口，搜索 `Fill` 与索引器。`_indexMask` 是容量减一。容量 4 时，二进制掩码为 `11`，`sequence & 3` 只保留最低两位。在纸上算 3、4、5、8 的下标。
3. 另起一轮把容量改为 6，在构造后加一条日志，记录异常类型与是否打印过这条日志。如果把同一掩码算法套给容量 6，`2 & 5` 会得到什么？再看为什么不能随意去掉检查。

**给自己留一条阅读记录**　“我看到了 ______。`______` 方法里的 ______ 解释了它。如果改成首次访问时创建，______ 时刻的读数会不同。”后面四课也用这三个问题读源码。

### 源码定位

- [RingBuffer.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/RingBuffer.cs#L46-L58)：看基类构造中的容量检查、`_entries` 长度和 `_indexMask`。
- [泛型 RingBuffer 的构造与 Fill](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/RingBuffer%601.cs#L23-L36) → [单项索引器](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/RingBuffer%601.cs#L147-L154)：对照 `_bufferPadRef`、`_bufferSize` 和 `this[long sequence]`，找工厂调用与 `InternalUtil.Read<T>` 各出现在哪里。
- [EventProcessor.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessor.cs#L149-L156) → [Sequence.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Sequence.cs)：从 `_dataProvider[nextSequence]` 跟到 `OnEvent`、`_sequence.SetValue`；再对照 `_value` 的 `FieldOffset`、`Value`、`SetValue` 和 `SetValueVolatile`。

**想一想**　容量 4 的实验发布 9 笔，工厂只创建了 4 个 `OrderEvent`。若每笔还执行 `new byte[100]` 并把数组留在列表里，这次工厂计数会改变吗？能靠工厂计数证明程序没有别的分配吗？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　容量 4 的三次计数为 0、4、4，容量 8 时为 0、8、8。构造后就能区分两种实现。容量 4 时，序号 3、4、5、8 的下标为 3、0、1、0。容量 6 在构造时就抛出 `ArgumentException`，`2 & 5` 为 0，而 `2 % 6` 为 2。

**参考思路**　工厂仍只被调用 4 次。它只数环中的事件对象，9 次创建数组以及列表自身的分配都不在这个数字里。要看整个进程的分配量，可用 [D47](../../Week10/Day2/README.md) 的测量方法。

</details>

[上一天：关闭超时与恢复](../../Week7/Day5/README.md) · [课程目录](../../README.md) · [下一天：复用前的检查](../Day2/README.md)
