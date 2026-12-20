# Week4/Day5（全程第20天）：等待策略

[上一天](../Day4/README.md) · [课程目录](../../README.md) · [下一天](../../Week5/Day1/README.md)

## 今天要解决的问题

昨天 B 等 A 公布进度。假如两者都用 `BlockingWaitStrategy`，生产者没发数据和 A 迟迟没返回时，B 都会睡着吗？今天比较三种策略在空闲、低速、短突发下的表现，再加入慢前置阶段。交付源码差异表、12 组 CPU 与完成时间记录，以及一条有适用条件的选型建议。

## 项目与运行

独立项目 [WaitStrategyLab](WaitStrategyLab.csproj)（.NET 10、Disruptor 6.0.1）。[Program.cs](Program.cs) 的 `Main` 目前为空。参考[昨天的 A → B 依赖、暂停与任务收尾](../Day4/README.md)，在此手写策略切换、负载驱动、计时和结果汇总，不改原项目。

在本日目录运行，不附加调试器。空入口运行时暂时没有结果：

```powershell
dotnet run -c Release --project ./WaitStrategyLab.csproj
```

## 核心概念

单生产者发布到 15 时，第一阶段能等到 15；若 A 只公布到 12，B 仍不能读 13。`CursorValue` 看生产者游标，依赖组的 `Value` 看前置进度的最小值；没有显式前置时就看游标。等待目标不同，即使选了同一个策略，实际走的循环也可能不同。

阻塞让线程等通知；让出给调度器一次改派机会，不保证一定换线程；忙自旋反复读进度，可能占满一个核心。比如空闲时两组都处理 0 条，吞吐量无法告诉你谁付出了更多 CPU，要看相同墙钟时间内进程用了多少 CPU 时间。

## 定向阅读

1. B 要读 10。生产者只发布到 9，或已经发布到 10 但 A 只完成到 9，B 分别在等谁？在 `BlockingWaitStrategy` 及它调用的依赖组里找出两段等待。
2. 对照 Blocking、Yielding 和 BusySpin，没数据时各自执行什么操作？空闲 3 秒和短突发时该记录哪些量，才看得出 CPU 成本与响应差异？

| 顺序 | 文章链接 | 只读这些内容 | 时间预算 |
| --- | --- | --- | --- |
| 必读 | [线程调度](https://learn.microsoft.com/zh-cn/dotnet/standard/threading/scheduling-threads) | 文章开头的优先级、时间片与操作系统差异；无需运行大段优先级示例。 | 6分钟 |
| 必读 | [Disruptor-net等待策略](https://github.com/disruptor-net/Disruptor-net/wiki/Wait-strategies) | 内置策略、设计说明及版本变化；接口以 6.0.1 源码为准。 | 10分钟 |
| 查阅 | [SpinWait（英文API参考）](https://learn.microsoft.com/en-us/dotnet/api/system.threading.spinwait?view=net-10.0) | Remarks 及 `NextSpinWillYield`、`SpinOnce`；理解自旋与让出，不抄旧式普通 bool 示例作为发布协议。 | 4分钟 |

共 20 分钟；[章节对照](../../阅读资料.md)。在策略阅读时对照[固定提交](https://github.com/disruptor-net/Disruptor-net/tree/912e2334d91e336209dfb34b26b7d0a24d30a6ae)，只读以下调用点。跳过 7.x 的 `ISequenceWaiter`、异步与混合策略。

- 从 [SequenceBarrier.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SequenceBarrier.cs) 的 `WaitFor` 找到 `_waitStrategy.WaitFor`。看 [DependentSequenceGroup.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/DependentSequenceGroup.cs) 的 `_cursor`、`_dependencies`、`CursorValue` 和 `Value`。
- [BlockingWaitStrategy.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/BlockingWaitStrategy.cs)：追 `WaitFor` 的 `Monitor.Wait(_gate)`，再回到依赖组 `AggressiveSpinWaitFor` → `AggressiveSpinWaitForImpl`，看它何时调用 [AggressiveSpinWait.SpinOnce](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/AggressiveSpinWait.cs)。
- [YieldingWaitStrategy.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/YieldingWaitStrategy.cs) 的 `_spinTries`、`ApplyWaitMethod` 与 [BusySpinWaitStrategy.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/BusySpinWaitStrategy.cs) 的 `WaitFor` 并排读。最后沿 `SequenceBarrier.CancelProcessing` 查三者的 `SignalAllWhenBlocking` 和取消检查。

## 常见误区

- `Blocking` 不承诺所有等待都阻塞；`Thread.Yield` 也不承诺固定休眠时间。不要用策略名称预填实测排名。
- 进程 CPU 包含生产者、消费者、主控和运行时。加 A 后的差值不能全部归给 B；主控忙轮询也会污染读数。
- 消费者等待数据和生产者等空槽是两件事。更换等待策略不会直接让未完成的槽位变得可写。

## 120 分钟实验

### 00～10 分钟：锁定比较条件

- [ ] 记录系统、运行时、可用逻辑处理器数和后台负载。三种策略都用容量 1024、单生产者、一个末端 B，B 只核对从 0 开始的连续编号并计数。先在 12 行里预测 CPU 和完成时间方向。
- [ ] 每组新建环与处理器，用 `RingBuffer<T>.CreateSingleProducer` 传入同一组要测的策略，按昨天的方法注册末端、保存启动任务。每种配置先单独预热，预热数据和启动、停止耗时不入表。

### 10～30 分钟：把等待拆成两段

- [ ] 按阅读路线填源码差异表。假设生产者已发布、A 未完成，手指沿代码走一遍，写下 B 还会不会进入监视器等待。

### 30～50 分钟：先量空闲

- [ ] 等每个处理器通过 `OnStart` 发出就绪信号，再同步采样 `Stopwatch` 和当前进程的 `TotalProcessorTime`。主控非忙等约 3 秒，不发事件、不刷屏，再采一次。三种策略各做一轮。
- [ ] 墙钟与 CPU 差值都换成毫秒。统一用**一个逻辑处理器满载为 100%**：`CPU% = Δ进程CPU毫秒 / Δ墙钟毫秒 × 100`。多线程合计可以超过 100%。若复用 `Process` 对象，采样前 `Refresh()`。

### 50～75 分钟：只改变输入节奏

- [ ] 低速：逐条发 30 条，目标间隔 100 ms，按 `Stopwatch` 目标时刻安排，主控等待时让出 CPU。短突发：连续逐条发 512 条，不插延时。三策略各做两组；都从 0 编号，成功申请后保证填写并发布。
- [ ] 就绪后、首条申请前开始计时，记最后一次发布返回时刻和 B 完成末条校验的信号。主控等发布结束且收到该信号后立即取结束样本。记发送耗时、实际发送率、墙钟总耗时、CPU 差值和处理数；进度核验与关闭放在样本外。

### 75～105 分钟：让 B 明确等一次 A

- [ ] 复制 512 条突发配置，只把拓扑换成慢 A → B。B 的屏障依赖 `A.Sequence`，仍由 B 限制复用。A 在 0 首次回调时报告进入，再限时等放行。主控发完后等 A 报到，核对游标、A/B 进度，非忙等约 300 ms 后放行。记录实际暂停时长，不扣除它。
- [ ] 三种策略分别重做，仍用突发的采样边界。主控用 `finally` 释放 A，所有信号与完成等待都设超时；超时保留快照并判失败。每轮停发、放行、限时核对末端，再对所有处理器 `Halt()` 并限时等任务结束，未退出不开始下一轮。

### 105～120 分钟：选一个适用场景

- [ ] 逐策略比较空闲和慢依赖，再对比相同负载下的三个策略。检查处理数和任务终态，异常样本不参与选择。写一句“机器有多少空闲核心、负载如何、我愿付多少 CPU 换什么”，并列出需要复测的现象。

## 验证与记录

环境、逻辑处理器数、后台负载、预热方式与超时：待填。先填源码差异，实测后另写可能原因。

| 策略 | 生产者未到：源码位置与动作 | 前置未到：读谁、怎样等 | 停止如何生效 |
| --- | --- | --- | --- |
| Blocking | 待填 | 待填 | 待填 |
| Yielding | 待填 | 待填 | 待填 |
| BusySpin | 待填 | 待填 | 待填 |

实际发送率用 `N / 发送耗时秒`，总墙钟含等待末端的时间。时间短到无法分辨时写“低于分辨率”，不算无穷大或零成本。所有行均需核实正常退出；空闲无发送率，慢依赖行另附暂停时长及进度快照。

| 策略 / 负载 | 验收标准 | 自己预测 | 实测墙钟 ms / CPU ms / CPU% | 实测发送 ms、条/s、完成数与退出 |
| --- | --- | --- | --- | --- |
| Blocking / 空闲 | 约 3 秒，0 条 | 待填 | 待运行 | 待运行 |
| Yielding / 空闲 | 约 3 秒，0 条 | 待填 | 待运行 | 待运行 |
| BusySpin / 空闲 | 约 3 秒，0 条 | 待填 | 待运行 | 待运行 |
| Blocking / 低速 | 30 条有序 | 待填 | 待运行 | 待运行 |
| Yielding / 低速 | 30 条有序 | 待填 | 待运行 | 待运行 |
| BusySpin / 低速 | 30 条有序 | 待填 | 待运行 | 待运行 |
| Blocking / 突发 | 512 条有序 | 待填 | 待运行 | 待运行 |
| Yielding / 突发 | 512 条有序 | 待填 | 待运行 | 待运行 |
| BusySpin / 突发 | 512 条有序 | 待填 | 待运行 | 待运行 |
| Blocking / 慢依赖 | 暂停时 B 未推进，放行后 512 条 | 待填 | 待运行 | 待运行 |
| Yielding / 慢依赖 | 暂停时 B 未推进，放行后 512 条 | 待填 | 待运行 | 待运行 |
| BusySpin / 慢依赖 | 暂停时 B 未推进，放行后 512 条 | 待填 | 待运行 | 待运行 |

## 排错

- 空闲 CPU 一直很高：查旧任务是否退出、主控是否在自旋、是否持续打印。确认用了差值，而非进程启动以来的累计时间。
- 突发 CPU 差值为 0：先检查计时精度，保留原值。可对所有策略等量重复并汇总两种时间再相除，不用一次短样本排 P99。
- 慢依赖轮没出现等待：在放行前检查游标应为 511、A/B 进度仍为 -1。若 B 已推进，检查是否错误地也用无依赖屏障；若 A 已自行超时，本轮无效。

## 验收清单

- [ ] 三行源码记录区分游标等待、依赖等待和退出动作，能解释 Blocking 下为何仍可能观察到 CPU 消耗。
- [ ] 12 行都有预测、同口径墙钟与 CPU 数据、处理数和退出证据；非空行含实际速率，慢依赖有暂停快照。
- [ ] 选型理由同时引用 CPU、完成耗时和可用核心，说明调度、采样精度与新增线程的影响，不声称固定延迟。

## 不看资料回答

1. 容量 1024 已满，消费者卡在慢回调里，生产者正在 `Next()` 中等待。把 Blocking 换成 BusySpin 就能释放槽位吗？哪项进度要先变？
2. BusySpin 的空闲 CPU 更高，短突发却没更快。若可用核心很少，自旋可能影响哪些线程？怎样做一组能检验这个推测的对照？
3. 8 个逻辑处理器，墙钟 3 秒，进程累计使用 2.4 秒 CPU。按单核满载和整机满载分别计算是多少？若有两个线程同时忙满 3 秒，前一种口径又是多少？

<details>
<summary>答完再展开：参考答案</summary>

1. 不能。被卡住的是业务回调，不是等待新事件的循环。最慢的受保护末端必须公布到待覆盖的旧序号，生产者才能复用对应槽位；仅进入回调不算完成。
2. 自旋可能与生产者、前置 A 或其他可运行线程争用核心，反而拖慢发布和依赖推进。保持输入、拓扑和策略不变，分别在核心空闲与受控竞争环境下重复，记录发送耗时、总耗时与 CPU，再用 Blocking 做同样对照。一次结果不能证明因果。
3. 单核口径 `2.4/3=80%`，整机口径再除以 8，得到 `10%`。两个线程同时各用满 3 秒则累计 6 秒，是 `200%`；别把进程 CPU 时间当墙钟时间。

</details>

## 选做拓展

固定等待策略和业务总工作量，把两个很轻的串行处理器合并成一个，对比合并前后的 CPU 与完成时间，注明少了哪次线程间协调。

## 下一步

下周把等待策略、容量、单写模式和负载作为完整订单项目的显式配置。带上今天的选择理由，用正常、无效、慢处理和突发四种场景重新验收。

## 学习记录

- 实验与实际命令：待填
- 原始读数、快照位置与验收状态：待填
- 我能解释的机制与选型条件：待填
- 未决问题与复测计划：待填
