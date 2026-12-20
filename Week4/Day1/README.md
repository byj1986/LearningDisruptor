# Week4/Day1（全程第16天）：RingBuffer 与 Sequence 源码

[上一天](../../Week3/Day5/README.md) · [课程目录](../../README.md) · [下一天](../Day2/README.md)

## 今天要解决的问题

上周你靠末端进度判断能否关闭流水线。现在换个角度：容量只有 8，为什么能处理 1000 条订单？如果事件对象一直复用，为什么进程还在分配内存？

今天从工厂一路追到回调和进度更新。交付版本与提交号、至少 4 个源码定位点、一张对象关系图，以及工厂计数、回绕和分配对照记录。

## 项目与运行

独立项目 [RingBufferInternalsLab](RingBufferInternalsLab.csproj)（.NET 10、Disruptor 6.0.1）。[Program.cs](Program.cs) 的 `Main` 目前为空，直接运行无输出。在这里手写引用类型事件、带计数的工厂、单个处理器和分轮驱动。参考[第 8 天的回绕观察](../../Week2/Day3/README.md)与[第 15 天的关闭流程](../../Week3/Day5/README.md)，不改旧项目。

在本日目录运行：

```powershell
dotnet run -c Release --project ./RingBufferInternalsLab.csproj
```

## 核心概念

- **槽位是容器，订单是内容。** 容量 8 时，序号 2 和 10 的逻辑下标都是 2。给每个对象一个构造后不变的 `SlotId`，每次发布重写 `OrderId`。比较两个编号，就能分辨谁在复用。
- **进度规定何时可以改写。** 消费者还在读 2 时，生产者不能重写它来装 10。处理器通过 `Sequence` 公布进度；它存的是数值，不持有订单副本。回调外要用订单就先复制所需值。
- **工厂计数、分配字节、GC 次数回答不同问题。** 工厂只统计建了多少个事件；一次日志格式化也可能产生新字符串。新对象可以暂时留在托管堆上，不必当场触发回收。

## 定向阅读

1. 哪个循环调用事件工厂？容量为 8 时，从序号 8 到实际数组地址，哪些计算决定逻辑下标，哪些只为两端留白？
2. `Sequence` 把进度放在哪里？沿读写方法追到线程可见性操作，它们与创建、回收对象有什么区别？

| 顺序 | 文章链接 | 只读这些内容 | 时间预算 |
| --- | --- | --- | --- |
| 必读 | [垃圾回收的基本知识](https://learn.microsoft.com/zh-cn/dotnet/standard/garbage-collection/fundamentals) | 内存分配、托管堆与代；理解分配量和 GC 次数是不同指标。 | 8分钟 |
| 必读 | [Disruptor 6.0.1对应源码](https://github.com/disruptor-net/Disruptor-net/tree/912e2334d91e336209dfb34b26b7d0a24d30a6ae) | 定位 RingBuffer 初始化、槽位访问及 Sequence 布局；只追踪本日指定符号。 | 12分钟 |

共 20 分钟；[原书与文章对照](../../阅读资料.md)。按下面的顺序读，先跳过批量索引器、指针实现和其他事件类型：

- [RingBuffer.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/RingBuffer.cs#L46-L58)：看基类构造中的容量检查、`_entries` 长度和 `_indexMask`。
- [泛型 RingBuffer 的构造与 Fill](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/RingBuffer%601.cs#L23-L36) → [单项索引器](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/RingBuffer%601.cs#L147-L154)：对照 `_bufferPadRef`、`_bufferSize` 和 `this[long sequence]`，找工厂调用与 `InternalUtil.Read<T>` 各出现在哪里。
- [EventProcessor.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Processing/EventProcessor.cs#L149-L156) → [Sequence.cs](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Sequence.cs)：从 `_dataProvider[nextSequence]` 跟到 `OnEvent`、`_sequence.SetValue`；再对照 `_value` 的 `FieldOffset`、`Value`、`SetValue` 和 `SetValueVolatile`。

## 常见误区

- 数组两端的填充不算业务槽位。不要用底层数组的总长度预测工厂次数。
- `Volatile` 读写负责可见性；字段前后留空是为了降低不同核心写同一缓存行的干扰（伪共享）。二者都不能证明程序没有分配。
- 保存事件引用再回头看，会看到新订单。证据应是回调当时抄下的序号和字段值。

## 120 分钟实验

### 00～10 分钟：先画出你以为的对象

- [ ] 复述上周谁能改事件、怎样确认末端完成、出错怎样结束。把未通过项记在末尾。
- [ ] 用 `dotnet nuget locals global-packages --list` 找到包目录，核对 `disruptor/6.0.1/disruptor.nuspec` 的 `repository commit`。先填三轮工厂次数与回绕预测。

### 10～30 分钟：把源码位置和问题配对

- [ ] 按表阅读，给下方四个定位点各记一条“文件、符号、关键表达式、解释的现象”。区别 `Volatile.Read`、`Volatile.Write` 与额外的内存屏障。

### 30～50 分钟：只改消息数

- [ ] 每轮新建容量 8 的实例，用五参构造显式指定 `ProducerType.Single` 和 `BlockingWaitStrategy`。工厂每次返回新实例并分配唯一 `SlotId`；构造后先记计数。
- [ ] 分别发布 `N=0、8、1000`，订单编号从 0 起。用 `Start()` 返回的环做有截止时间的 `TryNext` 重试，成功后完整填写并在 `finally` 发布。记录末端处理数和最终工厂次数。空轮不等第一条事件。

### 50～75 分钟：跟一只槽位走三圈

- [ ] 在 1000 条那轮，用预留空间抄下序号 0、8、16 对应的 `SlotId`、`OrderId`；在回调外比较。画出环、数组、事件对象和处理器进度的关系，标清哪个值会变。
- [ ] 观察 `GetSequenceValueFor(处理器实例)`，限时等它到 `N-1` 后再汇总。停止投递，限时 `Shutdown(TimeSpan)`；超时记失败并 `Halt()`，限时确认 `OnShutdown`，未退出不启动下一轮。

### 75～105 分钟：只改一处分配

- [ ] 圈出装箱、字符串、日志、集合扩容和对象复制。先预测增加一处动态字符串构造对工厂次数和总字节的影响。
- [ ] 两种模式各预热，再各跑 1000 条。只切换回调是否构造并保存最后一条动态字符串；结束后读取它，不逐条打印。都从启动就绪后量到末端完成，取 `GC.GetTotalAllocatedBytes(true)` 前后差，另记各代 `GC.CollectionCount` 差值。

### 105～120 分钟：核验解释

- [ ] 用图解释为什么可以复用对象但不能保留上一轮订单引用。把两个分配读数与工厂次数并排比较，注明框架噪声与未测的缓存效果。

## 验证与记录

包版本 / 提交号：待填。对象图位置：待填。先填预测，再运行；下列标准不是实测。

| 场景（容量 8） | 验收标准 | 自己预测 | 实测：构造后/结束工厂数、处理数或专项读数 |
| --- | --- | --- | --- |
| 新环，0 条 | 工厂 8→8，处理 0，能关闭 | 待填 | 待运行 |
| 新环，8 条 | 工厂 8→8，处理 8 | 待填 | 待运行 |
| 新环，1000 条 | 工厂 8→8，处理 1000 | 待填 | 待运行 |
| 上轮序号 0、8、16 | 同一槽位，三份订单编号不同 | 待填 | 待填三组值 |
| 1000 条，不构造字符串 | 对账通过，记分配字节和各代回收次数 | 待填 | 待运行 |
| 1000 条，构造字符串 | 同口径，工厂数不变，解释字节差 | 待填 | 待运行 |

| 定位点 | 文件与符号 | 关键表达式及对应现象 |
| --- | --- | --- |
| 分配数组 | 待填 | 待填 |
| 填充事件 | 待填 | 待填 |
| 读取槽位 | 待填 | 待填 |
| 进度布局与读写 | 待填 | 待填 |

## 排错

- 工厂次数逐轮累加：检查计数器是否为共享静态字段、是否把预热算进正式轮。源码符号对不上时先核对提交，泛型文件名含反引号和数字 1。
- 第 9 条发不出：检查消费者是否已启动、是否卡在回调或等待主控。超时保留最后发布号和末端进度，不强写处理器序号。
- 分配差异不明显：检查动态结果是否被使用、采样是否覆盖消费者线程，排除调试输出后复测。不要把零次 GC 写成零分配。

## 验收清单

- [ ] 有包版本、提交、四处源码记录，能从索引器解释三次回绕取样。
- [ ] 三轮工厂数与处理数分别对账，空轮也有停止证据；图中区分对象、订单和进度。
- [ ] 两轮分配记录包含字节、GC 次数、测量边界；能说清布局意图和证据限度。

## 不看资料回答

1. 三个容量 8 的新环分别处理 0、8、1000 条。如果只把最后一个环改为容量 16，三轮工厂次数如何变化？哪两处代码能解释？
2. 每次回调再拼一条动态日志，工厂数和 GC 次数都没变。能据此断言没有额外分配吗？怎样验证？
3. 两个核心各自只写一个进度，从不争同一个变量。若这两个值落在同一缓存行，为什么仍可能变慢？字段留白能保证提速吗？

<details>
<summary>答完再展开：参考答案</summary>

1. 原来是 8、8、8，改后是 8、8、16。`Fill` 按逻辑容量逐个调用工厂，索引器按掩码取回已有对象；处理数和数组两端的留白都不增加调用次数。
2. 不能。日志可能创建字符串、参数数组或装箱对象，堆上还有空间时不必回收。固定输入和计时边界比较进程累计分配字节的差值；只读生产线程会漏掉回调分配。
3. 缓存一致性以缓存行为单位，一个核心写入会让另一核心持有的副本失效。留白意在减少这种伪共享，但实际布局、硬件和线程调度都会影响效果；源码只能说明意图。

</details>

## 选做拓展

验收后看 [ValueDisruptor 入口](https://github.com/disruptor-net/Disruptor-net/blob/912e2334d91e336209dfb34b26b7d0a24d30a6ae/src/Disruptor/Dsl/ValueDisruptor%601.cs)，列出对事件类型和访问方式的要求，不迁移主实验。

## 下一步

明天让消费者停在某个确定的序号，推算生产者最远能写到哪里，再用 `TryNext` 核对。

## 学习记录

- 实验与实际命令：待填
- 结果、对象图与验收状态：待填
- 我能解释的机制：待填
- 未决问题与补练：待填
