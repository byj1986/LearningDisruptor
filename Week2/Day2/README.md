# D07 锁住完整的一步

第 2 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-2-周)

[上一天：丢掉的一次加法](../Day1/README.md) · [课程目录](../../README.md) · [下一天：原子操作](../Day3/README.md)

## 开始前

保留 [账户示例](Accout.cs) 和 `ManipulateAccount` 方法。先把 `Main` 中的 `await ManipulateAccount();` 换成 [D06](../Day1/README.md) 的双任务计数，再按下文加锁。

从仓库根目录运行 [SharedStateLab](SharedStateLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week2/Day2/SharedStateLab.csproj
```

## 今日实验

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

[上一天：丢掉的一次加法](../Day1/README.md) · [课程目录](../../README.md) · [下一天：原子操作](../Day3/README.md)
