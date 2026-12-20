# 第 8 周｜源码走读二：谁可以覆盖旧格

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 8 周阅读](../../阅读资料.md#第-8-周)

## 开始前

回看[第 24 天](../../Week2/Day5/README.md#d24-让环确定地变满)。今天读的是 `SingleProducerSequencer`。可以把它理解为负责发号和防止过早复用的管理员。仍然只有一个生产者。

从仓库根目录运行 [SingleSequencerLab](SingleSequencerLab.csproj)：

```powershell
dotnet run -c Release --project ./Week4/Day2/SingleSequencerLab.csproj
```

## D37 复用前的检查

第 8 周 · 第 2 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-8-周)

容量 4，想申请序号 4。它会占用序号 0 的位置，所以必须确认旧的 0 已被所有需要它的人用完。源码中的 `wrapPoint` 就是这条需要越过的旧边界。

1. 在 [Program.cs](Program.cs) 重现暂停窗口。记下将申请的最后一个序号 `hi`、容量 `size`、保护环的最小完成序号 `min`。用 `hi - size > min` 预判不能申请，再用 `TryNext` 验证。成功时仍须填好并发布。
2. 先算 `hi = 4, min = -1` 与 `hi = 4, min = 0`，再算一次拿两格时 `hi = 5, min = 0`。边界相等可以通过。最小进度是“最后已完成”，不是“下一个要读”。
3. 在下面的 `Next` 和 `TryNext` 路径找出什么时候重读最慢进度。缓存旧进度能减少跨线程读取；当缓存不足以证明安全时要重新确认。再定位 `Publish`，把它与第 19 天的游标日志对应起来。

### 源码定位

- [SingleProducerSequencer.cs：Next](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L113-L162) → `NextInternal` → `NextInternalOnWrapPointReached`。圈出 `_nextValue`、`_cachedValue`、`wrapPoint` 与 `current`，对照两个刷新条件和等待循环。
- [TryNextInternal](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L166-L197) → [HasAvailableCapacity](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L85-L110)。找 `DisruptorUtil.GetMinimumSequence` 如何读取 `_gatingSequences`，比较失败分支和成功分支对 `_nextValue` 的影响。
- [Publish](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L219-L234)：对照 `_cursor.SetValue` 与回绕检查里写入**旧位置**的 `SetValueVolatile`。再看 [SequenceGroups.AddSequences](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SequenceGroups.cs#L11-L37) 怎样初始化新注册的进度。

**过关**：三个纸面判断依次为不能、可以、不能。实验只要求稳定观察暂停和放行后的结果，不要求处理器恰好报告过 0，批量推进可能直接跳到 3。

**想一想：`Next()` 和 `TryNext()` 在容量不足时各把决定交给谁？**

<details>
<summary>先自己回答，再展开</summary>

前者内部等有位置，后者允许调用者得到失败，自行决定是否拒绝或再试。给外层任务加超时不等于中断内部的 `Next()`。

</details>

[上一天](../../Week4/Day1/README.md#d36-从工厂追到格子) · [目录](../../README.md) · [下一天：发布缺口](../../Week4/Day3/README.md#d38-发布缺口)
