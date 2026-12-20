# Week4/Day2（全程第17天）：单生产者序号协调

[上一天](../Day1/README.md) · [课程目录](../../README.md) · [下一天](../Day3/README.md)

## 今天要解决的问题

昨天看到序号 0 和 8 会用到同一个对象。要是消费者还没读完 0，谁来拦住 8？今天分别用真实暂停和手动进度模型找出放行边界。交付一张申请到发布的流程图、`Next` / `TryNext` / `Publish` 的源码位置和逐步边界表。

## 项目与运行

在独立项目 [SingleSequencerLab](SingleSequencerLab.csproj) 的空入口 [Program.cs](Program.cs) 手写两个实验：真实单消费者暂停、无处理器的序号模型。参考[第 10 天](../../Week2/Day5/README.md)的信号和截止重试、[昨天](../Day1/README.md)的下标算法，不覆盖前日项目。

在本日目录运行（.NET 10、Disruptor 6.0.1；未实现前无输出）：

```powershell
dotnet run -c Release --project ./SingleSequencerLab.csproj
```

## 核心概念

`gating sequence` 是限制槽位复用的进度，记录**最后已完成**的序号。初始 `-1` 表示连 0 都没完成。若有多个受保护的末端，就看最小值 `g`。

容量 `C`，上一次申请到 `p`，再要 `n` 个，新上界 `hi=p+n`，回绕点 `w=hi-C`。例如容量 8、已申请到 7，再要两个会用到 8、9，覆盖 0、1。即使 0 完成了，1 没完成也不能把整批交给生产者。`w` 是需要释放的旧序号，不是下标。

进度正常单调前进时，旧的最小值是保守估计。缓存足以证明安全就少读几次共享变量；不够时再查真实进度。申请成功只代表可以填槽，填完还要发布。

## 定向阅读

1. `Next` 用什么值计算回绕点？除回绕点越过缓存外，哪种缓存与当前申请位置的关系也会触发刷新？
2. `Next` 和 `TryNext` 怎样处理容量不足？沿着两条成功路径，找出哪个位置才公布这批新数据。

| 顺序 | 文章链接 | 只读这些内容 | 时间预算 |
| --- | --- | --- | --- |
| 必读 | [Disruptor 6.0.1对应源码](https://github.com/disruptor-net/Disruptor-net/tree/912e2334d91e336209dfb34b26b7d0a24d30a6ae) | 精读 `SingleProducerSequencer` 的 `Next`、`TryNext`、`Publish` 与回绕检查（wrap point）。 | 14分钟 |
| 查阅 | [LMAX指南](https://lmax-exchange.github.io/disruptor/user-guide/index.html) | 核对单生产者序号推进与 gating sequences 概念。 | 6分钟 |

共 20 分钟；[章节对照](../../阅读资料.md)。以下链接都固定到 6.0.1。先忽略异步屏障、轮询器和 Java 的具体方法签名。

- [SingleProducerSequencer.cs：Next](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L113-L162) → `NextInternal` → `NextInternalOnWrapPointReached`。圈出 `_nextValue`、`_cachedValue`、`wrapPoint` 与 `current`，对照两个刷新条件和等待循环。
- [TryNextInternal](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L166-L197) → [HasAvailableCapacity](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L85-L110)。找 `DisruptorUtil.GetMinimumSequence` 如何读取 `_gatingSequences`，比较失败分支和成功分支对 `_nextValue` 的影响。
- [Publish](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SingleProducerSequencer.cs#L219-L234)：对照 `_cursor.SetValue` 与回绕检查里写入**旧位置**的 `SetValueVolatile`。再看 [SequenceGroups.AddSequences](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/SequenceGroups.cs#L11-L37) 怎样初始化新注册的进度。

## 常见误区

- 从 `g=-1` 直接画到“已申请 11”不可达。必须先发布 0～7，允许末端完成一部分，才能继续申请。
- 消费者要读 4，等于最后完成 3。判断放行用 `w ≤ g`，相等时旧事件已经读完。
- `TryNext` 是一次真实申请。成功后要处理并发布；失败时不要使用 `out` 值。不要操作真实消费者拥有的 `Sequence`。

## 120 分钟实验

### 00～10 分钟：预测两种满环

- [ ] 画 8 个槽，先放 0～7。标出末端为 `-1` 时的占用，再把末端移到 3，预测能新增几个、是否能申请 12。先填表中自己的判断。

### 10～30 分钟：标出快慢路径

- [ ] 按上面的源码顺序读。在草图里分出缓存可用、刷新后放行、刷新后仍满三条路径。将两种申请方法在最后一条路径上的动作分别写清。

### 30～50 分钟：算出第一个危险槽位

- [ ] 把纸上的 0～3 替换成 8～11。对候选 12 分别写出逻辑下标、旧序号、回绕点和占用数 `p-g`。回答“等谁完成哪一条”，再预测 `g=4、5` 时的上界。

### 50～75 分钟：用真实暂停复现一次满环

- [ ] 五参构造显式选 `ProducerType.Single`，容量 8。消费者进入 0 的回调先报到，再限时等放行。主控发布 0、等报到、发完 1～7，然后只试一次 `RingBuffer.TryNext`。用信号控制时序，不用睡眠猜进度。
- [ ] 主控在 `finally` 放行，限时等消费到 7，再试申请 8 并核对恢复。每次成功都要填好并在 `finally` 发布；意外成功也要收尾并记失败。停发后限时 `Shutdown(TimeSpan)`，超时 `Halt()` 并限时等 `OnShutdown`。

### 75～105 分钟：只移动模型的末端进度

- [ ] 另建 `SingleProducerSequencer(8)` 和独立的 `Sequence(-1)`，在首次申请前 `AddGatingSequences`。这里没有并发、回调或事件内容，只有你扮演的生产者和消费者。
- [ ] 依表顺序做，整轮不重建。用 `TryNext(n, out hi)`，成功就 `Publish(hi-n+1, hi)`；失败保持上次的 `p`。只在表中 `g` 改变时用手动序号的 `SetValue` 表示旧数据已读完。每步核对 `Cursor` 和 `GetRemainingCapacity()`。

### 105～120 分钟：回到真实路径

- [ ] 画出 `Next` 到 `Publish` 的流程，附上 `TryNext` 的失败出口和三个源码位置。对比真实恢复后进度可能跳动、模型可以恰好推进一条的原因。

## 验证与记录

真实暂停：两次使用同一实例。记录 `TryNext` 返回值、成功时的序号、末端进度和退出信号。

| 时刻 | 验收标准 | 自己预测 | 实测 |
| --- | --- | --- | --- |
| 0 暂停，已发布到 7 | 申请 8 失败，未覆盖 0 | 待填 | 待运行 |
| 放行且已完成到 7 | 可取得 8，最终处理 9 条并退出 | 待填 | 待运行 |

模型：`p` 为操作前上界，`w` 用本次候选上界算；实测栏填成功与否、发布后游标和剩余容量。失败行没有新发布。

| 步骤：g / p / 申请范围 | w | 验收标准：结果，剩余容量 | 自己预测 | 实测 |
| --- | --- | --- | --- | --- |
| 1：-1 / -1 / 0～7 | -1 | 成功，0 | 待填 | 待运行 |
| 2：-1 / 7 / 8 | 0 | 失败，0 | 待填 | 待运行 |
| 3：3 / 7 / 8～11 | 3 | 成功，0 | 待填 | 待运行 |
| 4：3 / 11 / 12 | 4 | 失败，0 | 待填 | 待运行 |
| 5：4 / 11 / 12 | 4 | 成功，0 | 待填 | 待运行 |
| 6：4 / 12 / 13 | 5 | 失败，0 | 待填 | 待运行 |
| 7：5 / 12 / 13 | 5 | 成功，0 | 待填 | 待运行 |
| 8：5 / 13 / 14 | 6 | 失败，0 | 待填 | 待运行 |

## 排错

- 模型一直能申请：检查是否遗漏注册，或在发布之后才注册。注册会按当前游标设置初值；不能靠事后补挂模拟从未消费。
- 主控卡死：检查是否在负责放行的线程上调用了满环 `Next()`。它不会因观察超时自动取消。重做时用 `TryNext` 检验边界。
- 结果差一条：打印的是最后完成号还是下一待处理号？再核实真实项目没有用默认 `Multi` 构造。

## 验收清单

- [ ] 有真实暂停、恢复和关闭记录，无遗留等待；模型未修改运行中处理器进度。
- [ ] 八步模型逐行可达，能用回绕点解释每次成功和失败，包括相等边界。
- [ ] 流程图标出缓存刷新条件、最慢末端、两种申请的分歧和发布位置。

## 不看资料回答

1. 容量 8，申请到 11，末端完成到 3。若不经检查直接写 12，会破坏哪个下标里的哪条数据？至少放行到哪里才安全？
2. 同样申请 12，缓存仍为 3，真实最小进度已到 5。只看缓存会误判什么？若末端不再动，最多申请到哪一条？
3. 仍从 11 开始，两个末端分别完成到 8 和 4，一次申请 12～14 能成功吗？谁还要再完成几条？

<details>
<summary>答完再展开：参考答案</summary>

1. `12 & 7 = 4`，要覆盖旧序号 4；完成到 3 表示 4 还没处理。最慢末端至少到 4 就安全，无需等到 5。
2. `12-8=4` 大于缓存 3，缓存不能证明安全，但也不能直接判满。刷新到 5 后可以取得 12、13，14 将覆盖 6，必须再等。
3. 不能。整批看最高号，`14-8=6`，最慢末端 4 还需完成 5、6 两条。快端 8 不能替它释放；只验证批首会漏掉后两个槽。

</details>

## 选做拓展

新建同样的模型，先完成到 2、申请并发布到 6，再试一次申请 7～9。画出跨圈的三个下标，比较一次批量申请与逐个申请的失败边界。

## 下一步

明天把一个写者换成两个。即使每人申请到不同序号，后拿号的人也可能先发布，届时要重新判断游标能证明什么。

## 学习记录

- 实验与实际命令：待填
- 结果、流程图与验收状态：待填
- 我能解释的机制：待填
- 未决问题与补练：待填
