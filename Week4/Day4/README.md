# Week4/Day4（全程第19天）：消费者处理循环

[上一天](../Day3/README.md) · [课程目录](../../README.md) · [下一天](../Day5/README.md)

## 今天要解决的问题

昨天确认了哪些事件可以连续读。可是在 A → B 流水线里，A 的前两次回调都返回了，B 为什么还一条都没处理？今天把回调、批末和进度公布放到同一条时间线上。交付不超过 12 行的主循环说明、至少 4 处源码定位，以及正常、暂停、异常和停止的记录。

## 项目与运行

独立项目 [EventProcessorLab](EventProcessorLab.csproj)（.NET 10、Disruptor 6.0.1）。[Program.cs](Program.cs) 的 `Main` 为空。在这里手写逐条处理器、暂停开关、异常计数和主控。参考[第 9 天的批次](../../Week2/Day4/README.md)、[第 12 天的依赖](../../Week3/Day2/README.md)、[第 15 天的异常策略](../../Week3/Day5/README.md)和[昨天的底层启动方法](../Day3/README.md)，不覆盖原实验。

在本日目录运行，空入口没有实验输出：

```powershell
dotnet run -c Release --project ./EventProcessorLab.csproj
```

## 核心概念

假设 A 上一批公布到 4，这次能读 5～7。默认逐条处理器有三个不同的数：正在处理的 `nextSequence`、本批上界 `availableSequence`、对外可见的 `Sequence.Value`。当回调进入 6，5 的业务逻辑已经返回，但 A 可以等整批正常结束才公布进度。B 等的是 A 公布的值，听不到你在 5 里打的日志。

`endOfBatch` 表示到达本次处理区间的末项，不保证是生产者某批的末项或最后一条订单。异常处理器若选择记录并继续，进度还可能跨过失败项；业务成功数要单独统计。

## 定向阅读

1. 从 `EventProcessorFactory` 分别追踪 `IEventHandler<T>` 和 `IBatchEventHandler<T>`。要看逐条 `OnEvent` 与 `endOfBatch`，应跟进哪个重载、哪个处理器？
2. 找出下一待处理号、当前上界和公布进度。正常处理完一批、回调抛错后记录并继续，这两条路径分别在什么位置、用哪个值更新进度？

| 顺序 | 文章链接 | 只读这些内容 | 时间预算 |
| --- | --- | --- | --- |
| 必读 | [Disruptor 6.0.1对应源码](https://github.com/disruptor-net/Disruptor-net/tree/912e2334d91e336209dfb34b26b7d0a24d30a6ae) | 定位 `Processing/EventProcessor.cs` 与 `EventProcessorFactory.cs` 的主循环、进度发布与异常处理路径。 | 14分钟 |
| 查阅 | [事件处理器（Event Handlers）](https://github.com/disruptor-net/Disruptor-net/wiki/Event-Handlers) | 对照文档中的事件处理循环伪代码与 6.0.1 源码。 | 6分钟 |

共 20 分钟；[章节对照](../../阅读资料.md)。按下列顺序只追逐条路径，略过代理生成、值类型和异步处理器：

- [EventProcessorFactory.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessorFactory.cs)：比较 `Create<T>` 的最后一个参数和 `typeof`。`IEventHandler<T>` 对应 `EventProcessor<T,…>`；[BatchEventProcessor.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/BatchEventProcessor.cs) 服务于 `IBatchEventHandler<T>.OnBatch`，确认后返回主线。
- [EventProcessor.cs：ProcessEvents](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessor.cs#L129-L172)：依次找 `_sequenceBarrier.WaitFor`、`_batchSizeLimiter.ApplyMaxBatchSize`、`_dataProvider[nextSequence]`、`_eventHandler.OnEvent`。对比两个 `_sequence.SetValue` 与 `HandleEventException` 的先后。
- [Halt 与 Run](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessor.cs#L61-L122) → [SequenceBarrier.CancelProcessing](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SequenceBarrier.cs)：找 `_runState`、取消令牌和唤醒，再回看循环里的取消过滤条件与 `Run` 的 `finally`。

## 常见误区

- 先启动再逐条发布，不保证 4 条恰好成一批。今天要固定可读范围，先注册进度、整批发布，再启动底层处理器。
- `OnEvent` 内的“已进入”信号不能证明已返回。读取 `processor.Sequence.Value`，不要手动推进它。
- `Halt()` 是停止请求，不保证排空，也不会替你打开自设的暂停信号。任务终态要另查。

## 120 分钟实验

### 00～10 分钟：画三条进度线

- [ ] 假定 0～3 一次就绪，默认无批次上限、无手动提前报告。预测每条的批末标志，以及 A 暂停在 2 时已返回的条数、A 与 B 的公布进度。

### 10～30 分钟：为每条线找出处

- [ ] 按路线读，记下等待、取事件并遍历、调用回调、公布进度四处文件与符号。给正常结束、异常返回、屏障取消各画一个出口。

### 30～50 分钟：做一个批次可控的基准

- [ ] 用 `RingBuffer<T>.CreateSingleProducer` 建容量 8 的环。用 `EventProcessorFactory.Create` 分别创建 A、B：A 用 `ring.NewBarrier()`，B 用 `ring.NewBarrier(A.Sequence)`。先将末端 `B.Sequence` 注册给 `ring.AddGatingSequences`，避免发布后注册跳过旧事件。
- [ ] 一次申请 4 条，填好 0～3，成功申请后在 `finally` 发布整个范围。再分别 `Start` 两个处理器，保存两项任务。记 A 回调序号、批末标志、返回前的业务计数和 B 所见的 A 结果。限时等 B 公布到 3。

### 50～75 分钟：只改变 A 是否暂停

- [ ] 换新环重做同一批，A 进入 2、尚未计成功时发信号并限时等放行。主控等它报到，读取 A 已成功数、A 和 B 的 `Sequence.Value`、B 回调数，记录此时是否允许 B 读取 0。
- [ ] 在 `finally` 放开 A，再限时等 B 到 3，核对两阶段次序和字段。比较第 9 天自然形成的批次，说明为何这里能固定批末。

### 75～105 分钟：分开验证异常和停止

- [ ] 另开单处理器 A 轮，只注册 A 的进度。启动前用 `SetExceptionHandler` 安装会记录并返回的 `IExceptionHandler<T>`。同样预发 0～3，只在 2 抛一次普通业务异常，分别核对尝试、成功、失败、后续 3 和最终进度。
- [ ] 再用空环启动 A，以 `OnStart` 信号确认启动，不发布事件。请求 `Halt()`，记录 `OnShutdown` 和任务终态。启动信号只能证明开始运行，不能证明某一瞬间已经进入阻塞。
- [ ] 所有轮次都要收尾：正常先等末端，异常或超时记失败；外层 `finally` 停发、打开自设信号、对所有已启动处理器逐个 `Halt()`，再限时等全部任务并检查异常。未退出不开始新轮。

### 105～120 分钟：压缩为 12 行

- [ ] 用自己的话写出不超过 12 行的循环说明，要能从等待走到批末，并分出回调失败、屏障取消和退出通知。将每个分支指回一份记录。

## 验证与记录

| 观察点 | 验收标准 | 自己预测 | 实测：标志、进度、计数或终态 |
| --- | --- | --- | --- |
| 正常 A → B，0～3 就绪 | A 顺序回调，仅 3 为批末；B 读到四条正确结果 | 待填 | 待运行 |
| A 进入 2 暂停 | A 已成功 2 条，A/B 进度均 -1，B 尚未回调 | 待填 | 待运行 |
| 放行 A 后 | A/B 进度均 3，各成功 4 条 | 待填 | 待运行 |
| 单 A，2 抛错，记录返回 | 尝试 4、成功 3、失败 1；3 被处理，进度 3 | 待填 | 待运行 |
| 空环请求停止 | 无事件回调，进度 -1；收到关闭通知，任务已结束 | 待填 | 待运行 |

| 源码定位 | 文件、符号与关键条件 | 对应哪条观测 |
| --- | --- | --- |
| 等待与上界 | 待填 | 待填 |
| 遍历与读槽 | 待填 | 待填 |
| 回调与批末 | 待填 | 待填 |
| 正常与异常公布进度 | 待填 | 待填 |

## 排错

- B 提前读到数据：确认 B 依赖 `A.Sequence`，没有误用另一个无依赖屏障。若第一批整个消失，查注册是否晚于发布。
- 停在 2 时进度已经前移：核对是否提前启动、设置了 `MaxBatchSize` 或实现了提前报告。断点会改变时序，不拿调试耗时评价延迟。
- 抛错后等不到 3：检查实际安装的异常处理器是否重新抛出，查看任务异常；不要无限等一个已结束的处理器推进。

## 验收清单

- [ ] 四处定位与不超过 12 行的说明能串起等待、回调、公布、异常和停止。
- [ ] 暂停前后有 A/B 进度和业务计数，能解释为什么慢末端同时限制槽位复用。
- [ ] 异常轮成功与失败可对账，空环轮及所有已启动任务均有退出证据。

## 不看资料回答

1. 上一批已公布到 7，当前可读 8～11。默认回调停在 10 时，进度仍是 7 正常吗？如果把 `MaxBatchSize` 改成 2，哪些事件会被标成批末，停在 10 时已公布到哪里？
2. 处理器在等待下一条时收到 `Halt()`，和在 `OnEvent` 内等待自设信号时收到它，哪种情况仍可能迟迟不退出？主控应按什么顺序收尾？
3. 处理 10 时抛错，异常处理器记录后返回或重新抛出，当前循环分别还有机会处理 11 吗？为什么不能用进度换算业务成功数？

<details>
<summary>答完再展开：参考答案</summary>

1. 正常。默认这一批到 11 才结束，只有 11 是批末；限制为 2 后拆成 8～9、10～11，9 和 11 是批末，进入 10 时已公布到 9。不要把当前回调号当成公布值。
2. 屏障等待能收到取消与唤醒；自设等待不受它控制。主控要停发并保证释放自设信号，需要排空时先限时等末端，再请求停止并限时等任务。仅调用 `Halt()` 不能强行打断业务代码。
3. 记录返回后，异常分支会公布 10、推进下一待处理号，仍有机会处理 11；重新抛出则跳出当前循环，后面的进度更新不会执行。前一种情况下 10 已被跳过却不算成功，必须分开计数。

</details>

## 选做拓展

保持相同输入，实际改变 `IEventHandler<T>.MaxBatchSize`，对比 A 的批末分布与生产者一次发布的范围。

## 下一步

明天展开 `WaitFor`：当生产者没发布或前置阶段没完成时，等待线程各自在做什么、消耗多少 CPU？

## 学习记录

- 实验与实际命令：待填
- 循环说明、结果位置与验收状态：待填
- 我能解释的机制：待填
- 未决问题与补练：待填
