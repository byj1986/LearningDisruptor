# D15 空满与安全复用

第 3 周 · 第 5 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-3-周)

[上一天：序号与下标](../Day4/README.md) · [课程目录](../../README.md) · [下一天：先手动处理一笔](../../Week4/Day1/README.md)

## 开始前

将下方局部函数放进今天的同步 `Main`，调用语句写在函数后面。沿用四格数组，不需要启动其他线程。

从仓库根目录运行 [RingBufferLab](RingBufferLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week3/Day5/RingBufferLab.csproj
```

## 今日实验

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

1. 在片段下面先试 `Take(out _)`，再依次放 100～103，尝试放 104。打印每次的布尔值和两个进度。失败不能改变进度。
2. 取走一笔，重试 104，再用 `while (Take(out int id)) Console.WriteLine(id);` 清空。把最后的进度与空判断对照。
3. 合上例子复写 `Put`。口述如果写者先把 `write` 加一再填内容，另一个线程可能读到什么。这里只在纸上推演，不把这个模型当成线程安全的队列。

**本周过关**：空取和满写都失败。取到 100 后才可重用第 0 格，随后按 101～104 取出，最终两个进度都是 5。能说出 Channel 替你做了哪些事。

**想一想：为什么还要学习 Disruptor，给这个数组套一个锁不行吗？**

<details>
<summary>先自己回答，再展开</summary>

锁可以成为并发队列设计的一部分，但还要处理等待、通知和停止。更重要的是，若审计和计费都要看同一笔，取走一次就删除的模型不够。Disruptor 让不同处理器分别记录读到哪里，共用一圈存储。

</details>

[上一天：序号与下标](../Day4/README.md) · [课程目录](../../README.md) · [下一天：先手动处理一笔](../../Week4/Day1/README.md)
