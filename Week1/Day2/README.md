# 第 2 周｜多个人改同一份数据

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 2 周阅读](../../阅读资料.md#第-2-周)

[D06 丢掉的一次加法](#d06-丢掉的一次加法) · [D07 锁住完整的一步](#d07-锁住完整的一步) · [D08 原子操作](#d08-原子操作)

## 开始前

在 [Program.cs](Program.cs) 的 `Main` 里先注释 `WaitHandleSample();`，它演示等待信号，不是计数实验。保留 `async Task Main()`。每天在这里运行一组，把前一组留在独立方法里即可。暂时不用学习 `Mutex`、字符串驻留或自制锁。

从仓库根目录运行 [SharedStateLab](SharedStateLab.csproj)：

```powershell
dotnet run -c Release --project ./Week1/Day2/SharedStateLab.csproj
```

## D06 丢掉的一次加法

第 2 周 · 第 1 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-2-周)

**共享**是两段工作都能碰到同一份数据。`count++` 在纸上要分成读旧值、算新值、写回三步。结果会因这些步骤的穿插而改变，这种问题叫竞态条件。

1. 先不启动任务。模拟两个人同时看到余额 0，各存 1 元。这段代码刻意安排了一个可能的顺序。

```csharp
int count = 0;
int oldA = count;
int oldB = count;
count = oldA + 1;
count = oldB + 1;
Console.WriteLine(count);
```

2. 另起一轮，改成两个真正的任务。`Add` 写在 `Main` 内，所以两个任务都访问外面的同一个 `count`。

```csharp
int count = 0;
void Add() { for (int i = 0; i < 100_000; i++) count++; }
await Task.WhenAll(Task.Run(Add), Task.Run(Add));
Console.WriteLine(count);
```

3. 重跑几次。不要在循环里打印。再把第一段的 `oldB` 取值移到 A 写回之后，比较结果。

**过关**：能让纸上模拟稳定得到 1 和 2，指出被覆盖的那次写入。真实任务期望 200000，即使每次刚好正确也算实验完成，前提是能解释反例。

**想一想：把 WhenAll 换成两个单独的 await 就安全了吗？**

<details>
<summary>先自己回答，再展开</summary>

如果两项都已启动，改等待顺序不能阻止交错。如果先等完第一项再启动第二项，确实避免了本例的并发修改，但也放弃了重叠执行。

</details>

[上一天](../../Week1/Day1/README.md#d05-等齐与观察异常) · [目录](../../README.md) · [下一天：锁住完整的一步](#d07-锁住完整的一步)

## D07 锁住完整的一步

第 2 周 · 第 2 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-2-周)

两个人只能用同一把钥匙开账本。`lock` 让同一时刻只有一个线程进入由同一把锁保护的代码段，这段代码叫**临界区**。锁不会自动保护绕开它的人。

1. 沿用昨天双任务程序。在 `Add` 外面建一次 `var gate = new object();`，把循环体换成 `lock (gate) { count++; }`，重跑。想想如果在每次循环里 `new object()` 会怎样。
2. 打开 [Accout.cs](Accout.cs) 的 `Account.Debit`。`_balanceLock` 是每个账户自己的一把专用锁。圈出“检查够不够”和“扣钱”两行，解释为什么不能在两行之间开锁。
3. 单独跑下面这组，只问扣款总额，不指定哪个任务赢。最后可以再跑已有的 `await ManipulateAccount();`。

```csharp
var account = new Account(100);
var paid = await Task.WhenAll(
    Task.Run(() => account.Debit(80)),
    Task.Run(() => account.Debit(80)));
Console.WriteLine($"扣款 {paid.Sum()}，剩余 {account.GetBalance()}");
```

**过关**：计数为 200000；只成功扣一次，合计扣 80，剩余 20。如果两个任务各自新建账户，结果就不再回答同一个问题。锁内只放必要的同步操作，不能在 `lock` 内 `await`。

**想一想：只锁最后的减法行可以吗？**

<details>
<summary>先自己回答，再展开</summary>

不行。两个调用可能都在锁外看到 100，分别判定够扣。即使减法排队执行，最终也会透支。要保护的是“够扣才扣”这个整体规则。

</details>

[上一天](#d06-丢掉的一次加法) · [目录](../../README.md) · [下一天：原子操作](#d08-原子操作)

## D08 原子操作

第 2 周 · 第 3 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-2-周)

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

[上一天](#d07-锁住完整的一步) · [目录](../../README.md) · [下一天：收到通知再读](../../Week1/Day3/README.md#d09-收到通知再读)
