# Week4/Day3（全程第18天）：多生产者序号协调

[上一天](../Day2/README.md) · [课程目录](../../README.md) · [下一天](../Day4/README.md)

## 今天要解决的问题

昨天只有一个写者，按申请顺序填完再发布。今天 A 拿了 0 还在填写，B 却已经发布了 1。游标到了 1，消费者能处理几条？你要用两个生产者、一个按序消费者做出可重复的缺口，交付三轮时间线、状态快照和连续发布上界的源码解释。

## 项目与运行

独立项目 [MultiSequencerLab](MultiSequencerLab.csproj)（.NET 10、Disruptor 6.0.1）。[Program.cs](Program.cs) 只有空 `Main`。参考[第 14 天](../../Week3/Day4/README.md)的生产者标识和[昨天](../Day2/README.md)的容量控制，在这里手写双生产者、观察信号和顺序校验，不改旧实验。

在本日目录运行，空入口暂时无输出：

```powershell
dotnet run -c Release --project ./MultiSequencerLab.csproj
```

## 核心概念

把一个序号拆成三个问题：**谁拿到号？谁填完了？从下一条起能连读到哪？** 比如消费者下一条要 4，4、6 已发布，5 还没发布。它能先读 4，却不能跳去读 6。消费者关心的是连续前缀。

6.0.1 多生产者的两种申请不能混读：

- `Next` 用原子加法划出不重叠的号段，必要时再等旧槽释放。游标甚至可能已向前走，而调用还没返回。
- `TryNext` 先看容量，再尝试“只有游标仍是我刚读到的值才更新”（CAS）。别人抢先了就重读重试；容量不足才返回 `false`。拿号成功都不等于内容就绪。

发布时要记住是哪一圈。容量 8 时，0 和 8 用同一下标，但需要不同的可用标记，否则会把上一圈的发布当成这一圈的。

## 定向阅读

1. 沿 `MultiProducerSequencer.Next` 和 `Publish` 追踪序号 0。哪一步改变 `Cursor`，哪一步令 `IsAvailable(0)` 成立？中间由谁写数据？
2. `GetHighestPublishedSequence` 从哪里开始检查？若在 0～1 中先遇到 0 未发布，它会返回什么，为什么不能只查末项？

| 顺序 | 文章链接 | 只读这些内容 | 时间预算 |
| --- | --- | --- | --- |
| 必读 | [Disruptor 6.0.1对应源码](https://github.com/disruptor-net/Disruptor-net/tree/912e2334d91e336209dfb34b26b7d0a24d30a6ae) | 精读 `MultiProducerSequencer` 的 `Next`、`Publish`、`IsAvailable` 与 `GetHighestPublishedSequence`，对照 `TryNext`。 | 15分钟 |
| 查阅 | [Interlocked类](https://learn.microsoft.com/zh-cn/dotnet/api/system.threading.interlocked?view=net-10.0) | 对照 `Add` 与 `CompareExchange`，只在 `TryNext` 路径追 CAS 重试。 | 5分钟 |

共 20 分钟；[章节对照](../../阅读资料.md)。依次读这三处，略过指针分配、批量优化和异步流：

- [MultiProducerSequencer.cs：申请](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/MultiProducerSequencer.cs#L142-L227)：`NextInternal` 的 `_cursor.AddAndGet(n)` 与 `NextInternalOnWrapPointReached`；`TryNextInternal` 的 `HasAvailableCapacity` 与 `_cursor.CompareAndSet`。到 [Sequence.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Sequence.cs) 核实各自的 `Interlocked` 调用。
- [发布和可用性](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/MultiProducerSequencer.cs#L240-L312)：`Publish` → `CalculateIndex` / `CalculateAvailabilityFlag` → `SetAvailableBufferValue`。对照 `_indexMask`、`_indexShift` 和 `IsAvailable` 对 `_availableBufferPointer` 指向标记的读写。
- [SequenceBarrier.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SequenceBarrier.cs)：搜 `WaitFor` 和 `GetHighestPublishedSequence`，回到上一文件看 `lowerBound`、首次不可用处和循环结束两种返回值。

## 常见误区

- `Cursor` 反映申请位置，`IsAvailable` 只回答指定序号。二者都不能单独证明前面的序号已连续发布。
- “还没收到回调”也可能只是线程没被调度。除了处理数，还要在稳定的暂停窗口里直接查连续上界。
- 不要从另一个环查询状态，也不要由主控替 A 发布。成功申请者自己负责完成发布，`finally` 放行不是取消申请。

## 120 分钟实验

### 00～10 分钟：先写事件时间线

- [ ] 画四列：A、B、主控、消费者。标出 A 拿号、B 发布、主控取样、A 发布、消费追平。先填各阶段的游标、两个可用标记、连续上界与期望回调顺序。

### 10～30 分钟：分开追两条申请路径

- [ ] 对照源码，为每种申请方法记下“容量检查在原子操作之前还是之后、失败后做什么”。在可用性检查处标出下标和圈次各自来自哪里。

### 30～50 分钟：让观察和消费共用同一个环

- [ ] 每轮新建 `MultiProducerSequencer(8)`，把它传给 `RingBuffer<T>(事件工厂, 序号器)`，保留序号器供主控查询。这就是显式多生产者路径，无须再建一个 DSL 实例。
- [ ] 用 `Disruptor.Processing.EventProcessorFactory.Create` 连接环、`ring.NewBarrier()` 和一个 `IEventHandler<T>`。先用 `ring.AddGatingSequences` 注册处理器的 `Sequence`，再 `Start(TaskScheduler.Default, TaskCreationOptions.LongRunning)`，保存任务并限时确认启动。回调只记序号、生产者和业务编号的值。

### 50～75 分钟：固定缺口窗口

- [ ] A 用 `ring.Next()` 取得 0，写好内容并发“已取得”信号，限时等放行；主控等到信号才启动 B。B 取得 1、填写、发布，发布后才报到。全轮最多 3 条，不引入满环等待。
- [ ] 主控等 B 报到后、放行 A 前，读同一序号器的 `Cursor`、两个 `IsAvailable`、`GetHighestPublishedSequence(0, 1)`，再读处理器进度和线程安全计数。不要读 A 未发布的载荷。任一信号超时都判该轮失败。

### 75～105 分钟：补齐缺口并重复

- [ ] 主控用 `finally` 放行 A，即使断言失败也执行。A、B 各自在成功拿号后的 `finally` 发布一次；先备好可识别的失败状态，异常时不让半成品计入成功。限时等生产任务结束并检查异常。
- [ ] 等处理器进度到 1，记第二份快照。正常轮再发 2，等进度到 2，校验三条内容和顺序。总共做 3 轮，每轮都从新环的 0 开始。
- [ ] 每轮外层 `finally` 停止新投递、放开所有信号、限时回收生产任务，调用处理器 `Halt()` 并限时等启动时保存的任务结束。未退出不释放仍在使用的信号或继续下一轮。

### 105～120 分钟：逐格解释

- [ ] 将每轮时间线与源码中的首次缺口分支配对，圈出补发前后没变的量。区分“连续可读”与“回调已完成”，给每轮留下退出证据。

## 验证与记录

快照记 `Cursor / 可用0、可用1 / 连续上界 / 消费进度与回调数`。前两阶段查 `[0,1]`，后续查 `[0,2]`。补发与后续阶段都在消费者追平后取样；另附实际序号、生产者和业务编号时间线。

| 轮次与阶段 | 验收标准 | 自己预测 | 实测快照、顺序或异常 |
| --- | --- | --- | --- |
| 1：B 先发布 | 游标 1，仅 1 可用，上界 -1，回调 0 条 | 待填 | 待运行 |
| 1：A 补发 | 游标 1，两者可用，上界 1，消费 0、1 | 待填 | 待运行 |
| 1：追加 2 | 上界及进度 2，三条有序，任务退出 | 待填 | 待运行 |
| 2：B 先发布 | 上界 -1，未越过缺口 | 待填 | 待运行 |
| 2：A 补发 | 上界 1，消费 0、1 | 待填 | 待运行 |
| 2：追加 2 | 上界及进度 2，三条有序，任务退出 | 待填 | 待运行 |
| 3：B 先发布 | 上界 -1，未越过缺口 | 待填 | 待运行 |
| 3：A 补发 | 上界 1，消费 0、1 | 待填 | 待运行 |
| 3：追加 2 | 上界及进度 2，三条有序，任务退出 | 待填 | 待运行 |

## 排错

- A 拿到的不是 0：检查是否复用了上轮环，或在取得序号前就通知了 B。不要用随机 `Sleep` 调顺序。
- A 一直等：主控是否先等了 A 的任务才放行？观察等待应早于 A 的保护超时结束。超时不会自动停止生产者。
- 上界正确、处理数不对：检查是否等到了公布进度、记录是否跨线程安全，查看启动任务是否已失败。

## 验收清单

- [ ] 有 3 轮、9 份快照和对应时间线，能够用单项标记与连续上界排除“只是没调度”的解释。
- [ ] 能指出 `Next` 的原子加法和 `TryNext` 的 CAS 各在何处，说明与单生产者的不同。
- [ ] 每个成功申请都有发布记录，每轮追加事件可消费，生产任务和处理器都有结束证据。

## 不看资料回答

1. 两个生产者都在 `TryNext` 中读到游标 5，A 先把它改为 6。B 的 CAS 失败后一定能拿到 7 吗？若改用 `Next`，还会走这段 CAS 循环吗？
2. A 取得 0 后暂停，B 发布 1、2。A 补发前后，游标、三个可用标记和从 0 开始的连续范围分别怎样变化？能据此认定三条回调已结束吗？
3. 容量 8，0～7 已发布并消费，8 刚申请。只给槽位记一个上一圈留下的“已发布”布尔值会怎样？应额外核对什么？

<details>
<summary>答完再展开：参考答案</summary>

1. 不一定。B 要重读游标、重新检查容量，可能已满，也可能有其他人抢先。`Next` 用 `AddAndGet` 原子加法预留，再按需等容量；两种申请都不能证明 6 已填好。
2. 游标始终是 2。之前为假、真、真，从 0 起没有连续数据，上界 -1；之后全真，可连续读 0～2。发布只是允许读取，完成还要看消费者进度，不能拿游标当完成数。
3. 可能把旧 0 误当新 8 已发布。两者下标均为 0，但容量 8 时右移 3 位得到的圈次标记分别为 0 和 1；读取标记要与当前序号期望的标记比较。

</details>

## 选做拓展

在纸上让 0、2、3、5 先发布，依次补 1 和 4。每次从消费者的下一待处理号重新算连续上界，说明第二个缺口为何仍会挡住 5。

## 下一步

明天跟进拿到连续区间之后的处理循环，观察“已经进入回调”和“已经对外公布完成”之间还隔着哪些步骤。

## 学习记录

- 实验与实际命令：待填
- 快照、时间线位置与验收状态：待填
- 我能解释的机制：待填
- 未决问题与补练：待填
