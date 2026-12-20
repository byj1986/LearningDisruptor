# 第 2 周｜线程间怎样交接数据

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 2 周阅读](../../阅读资料.md#第-2-周)

[D09 收到通知再读](#d09-收到通知再读) · [D10 先写内容再发布](#d10-先写内容再发布)

## 开始前

从 [Program.cs](Program.cs) 的空 `Main` 开始，签名改成 `private static async Task Main()`。今天起自己写小实验。下面的代码放在方法体里，各段独立运行。每轮重新创建信号，不需要先研究处理器缓存。

从仓库根目录运行 [VisibilityLab](VisibilityLab.csproj)：

```powershell
dotnet run -c Release --project ./Week1/Day3/VisibilityLab.csproj
```

## D09 收到通知再读

第 2 周 · 第 4 天 · 约 60 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-2-周)

交接一份写好的订单时，读者要知道“现在可以读了”。`ManualResetEventSlim` 像一扇门：`false` 表示关闭，`Set()` 打开，`Wait` 等它打开。它会保持打开，直到 `Reset()`。这和一次只让一个人进入的锁用途不同。

1. 先在纸上标出哪一句写金额、哪一句发通知、哪一句读金额。再把这段放进 `Main`。

```csharp
using var ready = new ManualResetEventSlim(false);
int amount = 0;
Task writer = Task.Run(() => { amount = 100; ready.Set(); });
if (ready.Wait(TimeSpan.FromSeconds(2)))
    Console.WriteLine(amount);
else
    Console.WriteLine("未收到通知");
await writer;
Console.WriteLine(ready.Wait(0));
```

2. 在启动任务前也打印一次 `ready.Wait(0)`，它只检查、不等待。再跑一轮，删掉 `ready.Set()`，保留超时分支。最后恢复它。
3. 在正常轮加第二个等待读者，先把两个任务都保存好，等它们都退出再释放信号。不要在第一个读者通过时立即关门。

**过关**：正常轮从 `False` 到读出 100，最后仍为 `True`；漏通知轮进入超时分支。`using` 会在作用域结束时释放资源，因此不要让后台任务在退出后继续使用它。

**想一想：如果写者在读者开始等之前就 Set 了呢？**

<details>
<summary>先自己回答，再展开</summary>

门会保持打开，后来的读者也能通过。连续 `Set` 两次却不会储存两笔订单。需要每笔都保留时，应该用队列。

</details>

[上一天](../../Week1/Day2/README.md#d08-原子操作) · [目录](../../README.md) · [下一天：先写内容再发布](#d10-先写内容再发布)

## D10 先写内容再发布

第 2 周 · 第 5 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-2-周)

昨天的门既提供等待，也让读者在通过后看见写者在通知前写好的数据。今天把“发布”单独拿出来看。只做一次交接，一个写者，一个读者，发布后不再改内容。

`Volatile.Write` 像贴上“已写完”的标签；读者用 `Volatile.Read` **读到这个标签后**才读内容。它们约束相关内存操作的先后。它们不替你排队，也不承诺多久一定看到更新。

```csharp
int amount = 0, ready = 0;
Task writer = Task.Run(() =>
{
    amount = 100;
    Volatile.Write(ref ready, 1);
});
bool seen = SpinWait.SpinUntil(
    () => Volatile.Read(ref ready) == 1, TimeSpan.FromSeconds(2));
if (seen) Console.WriteLine(amount);
else Console.WriteLine("未观察到发布");
await writer;
```

1. 运行并标出四个动作：写金额、写标记、读到 1、读金额。`SpinUntil` 反复检查条件，会占用线程；这里只用来做短实验。
2. 第二轮不写标记，验证超时后不会读取金额。不要靠删去 `Volatile` 后偶尔读到旧值来证明规则。
3. 想象写者在读者取金额前又把金额改成 200。画出读者看到 1 却取得 200 的顺序。下周解决“第二笔来了怎么办”。

**本周过关**：能为“扣款检查和更新”“给计数器加一”“等交接通知”各选一种工具。能说出这个标志方案为什么只做一次，写不出时重跑昨天的双读者实验。

**想一想：把 count 读写都改成 Volatile，能解决第 6 天的问题吗？**

<details>
<summary>先自己回答，再展开</summary>

不能。两个人仍可以分别读到 0，再分别写回 1。可见性回答“看到发布后能读哪些内容”，原子性回答“这次更新中间能否被插入别的更新”。

</details>

[上一天](#d09-收到通知再读) · [目录](../../README.md) · [下一天：第一条队列](../../Week1/Day4/README.md#d11-第一条队列)
