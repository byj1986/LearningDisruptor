# D14 序号与下标

第 3 周 · 第 4 天 · 约 45 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-3-周)

[上一天：取消与正常完成](../Day3/README.md) · [课程目录](../../README.md) · [下一天：空满与安全复用](../Day5/README.md)

## 开始前

打开 [Program.cs](Program.cs)，保留同步 `Main`。这两天不用多线程，先弄清有限的空间怎样反复使用。这里手写的是单线程模型，不能给两个线程直接共用。

从仓库根目录运行 [RingIndexLab](RingIndexLab.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week3/Day4/RingIndexLab.csproj
```

## 今日实验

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

[上一天：取消与正常完成](../Day3/README.md) · [课程目录](../../README.md) · [下一天：空满与安全复用](../Day5/README.md)
