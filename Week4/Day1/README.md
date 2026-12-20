# 第 8 周｜源码走读一：对象在哪里

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 8 周阅读](../../阅读资料.md#第-8-周)

## 开始前

本周只读 [6.0.1 对应源码](../../阅读资料.md#源码版本)。先用以前的实验提问，再去找能回答它的几行。看不懂指针优化、泛型参数或内存布局时可以跳过。每次只留下一个“观察、方法名、解释”的笔记。

从仓库根目录运行 [RingBufferInternalsLab](RingBufferInternalsLab.csproj)：

```powershell
dotnet run -c Release --project ./Week4/Day1/RingBufferInternalsLab.csproj
```

## D36 从工厂追到格子

第 8 周 · 第 1 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-8-周)

第 21 天，发 9 笔却只建了 4 个对象。先想两个可能的实现：构造环时把所有格子填好，或者首次访问每一格时才创建。在哪个时间点数一次就能区分？

1. 在 [Program.cs](Program.cs) 复用[工厂计数实验](../../Week2/Day3/README.md#d21-找到回绕的那一格)。分别在构造前、构造后但未启动、排空后记次数。把容量从 4 改到 8 再试，始终发布 9 笔。
2. 沿下面的前两个入口，搜索 `Fill` 与索引器。`_indexMask` 是容量减一。容量 4 时，二进制掩码为 `11`，`sequence & 3` 只保留最低两位。在纸上算 3、4、5、8 的下标。
3. 尝试用 6 作容量，观察在构造还是第一次发布时失败。如果把同一掩码算法套给容量 6，`2 & 5` 会得到什么？再看为什么不能随意去掉检查。

### 源码定位

- [RingBuffer.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/RingBuffer.cs#L46-L58)：看基类构造中的容量检查、`_entries` 长度和 `_indexMask`。
- [泛型 RingBuffer 的构造与 Fill](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/RingBuffer%601.cs#L23-L36) → [单项索引器](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/RingBuffer%601.cs#L147-L154)：对照 `_bufferPadRef`、`_bufferSize` 和 `this[long sequence]`，找工厂调用与 `InternalUtil.Read<T>` 各出现在哪里。
- [EventProcessor.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessor.cs#L149-L156) → [Sequence.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Sequence.cs)：从 `_dataProvider[nextSequence]` 跟到 `OnEvent`、`_sequence.SetValue`；再对照 `_value` 的 `FieldOffset`、`Value`、`SetValue` 和 `SetValueVolatile`。

**过关**：容量 4 时三个次数为 0、4、4；容量 8 时为 0、8、8。能在源码指出“创建对象”和“按序号取对象”的不同位置。第 3 个入口留作了解进度的选读。

**想一想：预分配是否表示以后没有内存分配？**

<details>
<summary>先自己回答，再展开</summary>

只说明这组事件容器被预先创建并复用。若每笔都拼一段新字符串或新建数组，仍会产生分配。要回答整个程序的分配量，必须实际测量。

</details>

[上一天](../../Week3/Day5/README.md#d35-关闭超时与恢复) · [目录](../../README.md) · [下一天：复用前的检查](../../Week4/Day2/README.md#d37-复用前的检查)
