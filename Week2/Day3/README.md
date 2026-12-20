# D08 原子操作

第 2 周 · 第 3 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-2-周)

[上一天：锁住完整的一步](../Day2/README.md) · [课程目录](../../README.md) · [下一天：收到通知再读](../Day4/README.md)

## 开始前

把 [D06](../Day1/README.md) 的双任务计数复制到本项目 `Main`，替换 `await Task.CompletedTask;`。可选读 [Exchange 与 CAS 练习](InterLockedExchange.cs)。

从仓库根目录运行 [AtomicOperationsLab](AtomicOperationsLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week2/Day3/AtomicOperationsLab.csproj
```

## 今日实验

如果共享动作只有一个整数加一，可以让 `Interlocked.Increment` 一次完成更新。其他线程不能插进这次操作的读和写之间，这叫**原子性**。`ref` 表示把原变量交给方法修改。

1. 回到双任务计数程序，改用 `Interlocked.Increment(ref count);`。比较无保护、同一把锁和原子递增，保留各自的输出，不做速度排名。
2. 现在只有一张票，初值 0 表示无人领取。下面先用顺序调用了解“旧值符合预期才换新值”（比较并交换，CAS）。

```csharp
int owner = 0;
int a = Interlocked.CompareExchange(ref owner, 11, 0);
int b = Interlocked.CompareExchange(ref owner, 22, 0);
Console.WriteLine($"第一次看见 {a}，第二次看见 {b}，最终 {owner}");
```

3. 对调 11 和 22。再让两个任务各执行一次同样的领取操作，返回旧值，等齐后统计有几个旧值是 0。每轮把 `owner` 重新置 0。

**过关**：计数仍为 200000。顺序轮看到 0、11、11；并发轮恰好一人读到旧值 0。CAS 失败时没有自动重试。

**想一想：两次原子操作能否保证余额和流水一起更新？**

<details>
<summary>先自己回答，再展开</summary>

不能。两次操作之间仍有空隙。先用同一把锁维护跨字段规则，或者让一个消费者独占这份状态。后面汇总订单会用后一种方式。

</details>

[上一天：锁住完整的一步](../Day2/README.md) · [课程目录](../../README.md) · [下一天：收到通知再读](../Day4/README.md)
