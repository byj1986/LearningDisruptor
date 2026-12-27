# D08 原子操作

第 2 周 · 第 3 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-2-周)

[上一天：把检查和扣款锁在一起](../Day2/README.md) · [课程目录](../../README.md) · [下一天：收到通知再读](../Day4/README.md)

> **先预测**　两笔订单争最后一张券，`owner` 初始为 0，只有看到 0 才能写入自己的编号。11 先尝试领取，22 随后尝试。分别写下每人看到的旧值和两次尝试后的 `owner`。

## 开始前

使用 `static async Task Main()`。先取 [D06](../Day1/README.md) 的无锁计数版本，第二轮只保留下面的领取实验。

写好后，从仓库根目录运行 [AtomicOperationsLab](AtomicOperationsLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week2/Day3/AtomicOperationsLab.csproj
```

## 用一次更新决定谁领券

如果共享动作只有一个整数加一，可以让 `Interlocked.Increment` 一次完成更新。其他线程不能插进这次操作的读和写之间，这叫**原子性**。`ref` 表示把原变量交给方法修改。

1. 回到双任务计数程序，改用 `Interlocked.Increment(ref count);`。比较无保护、同一把锁和原子递增。写出三种做法分别保护了哪些操作，暂时不做速度排名。
2. 现在只剩一张券，初值 0 表示无人领取。下面先用顺序调用了解“旧值符合预期才换新值”（比较并交换，CAS）。`CompareExchange(ref 变量, 新值, 期望旧值)` 总是返回操作前读到的值。

```csharp
int owner = 0;
int a = Interlocked.CompareExchange(ref owner, 11, 0);
int b = Interlocked.CompareExchange(ref owner, 22, 0);
Console.WriteLine($"第一次看见 {a}，第二次看见 {b}，最终 {owner}");
```

3. 对调 11 和 22。再按 [D07 扣款实验](../Day2/README.md) 的 `Task.WhenAll` 写法，让两个任务分别返回 `CompareExchange` 的结果，统计有几个旧值是 0。每轮把 `owner` 重新置 0。

**想一想**　并发轮里，11 号拿到返回值 22，22 号拿到返回值 0。谁领到了券？如果把判断 `owner == 0` 和写入编号拆成两条普通语句，怎样的交错会让两个人都认为自己领到了券？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　原子递增后是 200000。顺序轮输出 `0、11、11`，交换后是 `0、22、22`。并发轮恰好一人的返回值是 0，另一人看到获胜者的编号。失败者不会自动重试。

**参考思路**　22 号看到旧值 0，比较成功并把 `owner` 改成 22。11 号读到 22，比较失败。比较与写入是一个原子操作。拆成普通的检查和赋值，两人就可能都通过检查。两次独立的原子操作也不能保证余额与流水同时更新。

</details>

[上一天：把检查和扣款锁在一起](../Day2/README.md) · [课程目录](../../README.md) · [下一天：收到通知再读](../Day4/README.md)
