# D15 空满与安全复用

第 3 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-3-周)

[上一天：序号与下标](../Day4/README.md) · [课程目录](../../README.md) · [下一天：先手动处理一笔](../../Week4/Day1/README.md)

> **先预测**　容量 4。队列为空时读写下标都是 0，放入 100～103 后两个下标又是多少？你要靠哪个数字区分空和满？

## 开始前

在今天的同步 `Main` 中写存取函数，调用语句写在函数后面。沿用四格数组，不需要启动其他线程。

写好后，从仓库根目录运行 [RingBufferLab](RingBufferLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week3/Day5/RingBufferLab.csproj
```

## 自己写出空和满的判断

D14 不检查旧数据是否已读。先在纸上设计一个条件，决定能不能覆盖旧格，再和下面的函数比较。

用 `write` 表示下一次要写的序号，`read` 表示下一次要读的序号，都从 0 开始。两者相差的就是积压数。下标相等既可能空也可能满，所以判断时保留完整序号。

```csharp
var slots = new int[4];
int write = 0, read = 0;
bool Put(int id)
{
    if (write - read == slots.Length) return false;
    slots[write % slots.Length] = id;
    write++;
    return true;
}
bool Take(out int id)
{
    if (write == read) { id = default; return false; }
    id = slots[read % slots.Length];
    read++;
    return true;
}
```

1. 在片段下面先试 `Take(out _)`（`out` 接收取出的值，`_` 表示这次忽略它），再依次放 100～103，尝试放 104。打印每次的布尔值和两个进度。失败不能改变进度。
2. 执行 `Take(out int first)` 并打印 `first`，重试 `Put(104)`，再用 `while (Take(out int id)) Console.WriteLine(id);` 清空。把最后的进度与空判断对照。
3. 合上例子复写 `Put`。口述如果写者先把 `write` 加一再填内容，另一个线程可能读到什么。这里只在纸上推演，不把这个模型当成线程安全的队列。

**想一想**　假设四格中依次是 100～103，审计和计费都要读取订单 100。即使给 `Take` 加锁，审计先取走 100 后，计费再调用一次 `Take` 能拿到它吗？若仍共用这四格，需要分别记录谁的进度才能安全覆盖 100？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　空时 `write - read = 0`，满时为 4，两次下标都相同。满时放 104 失败，取出 100 后重试成功，再取出 101～104。最后 `write = read = 5`。满时 `Put` 和本周默认模式的 `TryWrite` 都返回假，`WriteAsync` 可以等读者腾位。Channel 还提供并发协调和结束通知。

**参考思路**　共用一个 `read` 时，审计取走 100 后，下一次取到的是 101。加锁只能让两次取单排队。要让两人都看见 100，需要分别记录审计和计费的进度，双方都读完才可复用。第 6 周会真正验证它。

</details>

## 本周独立题

**第五笔来了**　输入编号 10～14，四格数组先放 10～13。先试一次 `Put(14)`，再取两笔，重试 14，最后读空。画出每一步的 `write`、`read` 和第 0 格内容。把操作换成有界 Channel 时，若想保留第五笔，应立即拒绝还是等待？谁来腾位？

卡住时回看[D12 的空位](../Day2/README.md)和 [D14 的下标](../Day4/README.md)。

<details>
<summary>独立题作答后再核对</summary>

放满时进度为 (4, 0)，失败后不变。取两笔后为 (4, 2)，重试成功后为 (5, 2)，最终为 (5, 5)。第 0 格从 10 变成 14，读出的总顺序仍为 10～14。Channel 可用 `WriteAsync` 等待，但必须有能继续运行的读者。

</details>

[上一天：序号与下标](../Day4/README.md) · [课程目录](../../README.md) · [下一天：先手动处理一笔](../../Week4/Day1/README.md)
