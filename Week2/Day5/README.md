# D10 先写内容再发布

第 2 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-2-周)

[上一天：收到通知再读](../Day4/README.md) · [课程目录](../../README.md) · [下一天：第一条队列](../../Week3/Day1/README.md)

## 开始前

把本项目的入口签名改为 `private static async Task Main()`。代码放在方法体内，先做一次发布，不需要引入昨天的信号对象。

从仓库根目录运行 [VisibilityLab](VisibilityLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week2/Day5/VisibilityLab.csproj
```

## 今日实验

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

[上一天：收到通知再读](../Day4/README.md) · [课程目录](../../README.md) · [下一天：第一条队列](../../Week3/Day1/README.md)
