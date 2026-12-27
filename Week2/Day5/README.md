# D10 先写内容再发布

第 2 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-2-周)

[上一天：收到通知再读](../Day4/README.md) · [课程目录](../../README.md) · [下一天：第一条队列](../../Week3/Day1/README.md)

> **先预测**　写者先写 `amount = 100`，再把 `ready` 设为 1，之后不再改金额。读者看到 1 时能读到多少？等了两秒仍没看到 1 时，能把 `amount` 当作交接成功的结果使用吗？

## 开始前

使用 `static async Task Main()`。只做一次交接，今天不用 D09 的信号对象。

写好后，从仓库根目录运行 [VisibilityLab](VisibilityLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week2/Day5/VisibilityLab.csproj
```

## 读到标记以后再读金额

昨天的门既提供等待，也让读者在通过后看见写者在通知前写好的数据。今天把“发布”单独拿出来看。先约定一个写者、一个读者，写者发布后不再改内容。

`Volatile.Write` 像贴上“已写完”的标签。读者用 `Volatile.Read` **读到这个标签后**才读内容。它们约束相关内存操作的先后。它们不替你排队，也不承诺多久一定看到更新。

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

1. 运行并标出写金额、写标记、读到 1、读金额这四个动作。`SpinUntil` 反复检查条件，会占用线程，这里只用来做短实验。
2. 第二轮只注释掉 `Volatile.Write(ref ready, 1);`，保留 `await writer;`，验证超时后不会读取金额。不要靠删去 `Volatile` 后偶尔读到旧值来证明规则。
3. 想象写者在读者取金额前又把金额改成 200。画出读者看到 1 却取得 200 的顺序。下周解决“第二笔来了怎么办”。

**想一想**　把 [D06](../Day1/README.md) 的 `count++` 换成先 `Volatile.Read(ref count)`，再用 `Volatile.Write` 写入旧值加一。若 A、B 都先读到 0，最终会是多少？要让两次加一都生效，你会用哪条语句？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　正常轮观察到 1 后读到 100，漏写标记则超时并打印“未观察到发布”。若按“写 100 → 发布 1 → 改为 200 → 读到 1 → 读金额”的顺序，读者可能拿到 200。这个标记无法保存两笔数据。

**参考思路**　A 和 B 都写回 1。`Volatile` 约束读写次序，无法把两次调用之间的计算合成一次原子更新。用 `Interlocked.Increment(ref count)`，或者用同一个 `lock` 包住整个更新。

</details>

## 本周独立题

**两张订单抢用一张卡**　给储值卡放入 300 分。订单 11 想扣 200 分，订单 13 想扣 150 分。余额不足时整笔拒绝。先写出所有合法的“成功编号、剩余金额”组合，再用 D07 的方法实现。另加一个共享的尝试计数器，使用一个原子操作记录每次申请。两项都结束后再打印。

卡住时回看[D07 的临界区](../Day2/README.md)。

<details>
<summary>独立题作答后再核对</summary>

合法结果是 11 成功、剩 100，或 13 成功、剩 150。恰好两次尝试，一次成功。检查和扣款用同一把锁，单个计数用 `Interlocked.Increment`。若只有一个线程在结束后汇总返回值，汇总本身不用加锁。

</details>

[上一天：收到通知再读](../Day4/README.md) · [课程目录](../../README.md) · [下一天：第一条队列](../../Week3/Day1/README.md)
