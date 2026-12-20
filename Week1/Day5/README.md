# 第 3 周｜用四个格子接力

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 3 周阅读](../../阅读资料.md#第-3-周)

[D14 序号与下标](#d14-序号与下标) · [D15 空满与安全复用](#d15-空满与安全复用)

## 开始前

打开 [Program.cs](Program.cs)，保留同步 `Main`。这两天不用多线程，先弄清有限的空间怎样反复使用。这里手写的是单线程模型，不能给两个线程直接共用。

从仓库根目录运行 [RingBufferLab](RingBufferLab.csproj)：

```powershell
dotnet run -c Release --project ./Week1/Day5/RingBufferLab.csproj
```

## D14 序号与下标

第 3 周 · 第 4 天 · 约 45 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-3-周)

给每份订单发一张一直增加的号码，柜子却只有四格。第 0 笔放第 0 格，第 4 笔回来又用第 0 格。这叫**回绕**。序号说明是第几次，下标说明放哪里。

```csharp
var slots = new int[4];
for (int seq = 0; seq < 10; seq++)
{
    int index = seq % slots.Length;
    slots[index] = 100 + seq;
    Console.WriteLine($"序号 {seq}，格子 {index}，订单 {slots[index]}");
}
```

1. 先写出前十个下标，再运行。这里 `100 + seq` 是业务订单号，故意和序号不同。`%` 是取余数。
2. 循环后打印 `string.Join(",", slots)`。追踪第 0 格被写了几次，原订单 100 还在不在？
3. 改用长度 3 再算。取余仍然有效。下周用到的库限制容量是 2 的幂，这属于实现的选择，不是圆形排列的数学要求。

**过关**：长度 4 的最后内容为 `108,109,106,107`。格子顺序不是时间顺序。今天故意无条件覆盖，明天再加保护。

**想一想：只有下标 1，能知道它是序号 1、5 还是 9 吗？**

<details>
<summary>先自己回答，再展开</summary>

不能。它们都落在同一格。必须另外记录进度，才能知道是哪一圈以及旧内容可否覆盖。

</details>

[上一天](../../Week1/Day4/README.md#d13-取消与正常完成) · [目录](../../README.md) · [下一天：空满与安全复用](#d15-空满与安全复用)

## D15 空满与安全复用

第 3 周 · 第 5 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-3-周)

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

[上一天](#d14-序号与下标) · [目录](../../README.md) · [下一天：先手动处理一笔](../../Week2/Day1/README.md#d16-先手动处理一笔)
