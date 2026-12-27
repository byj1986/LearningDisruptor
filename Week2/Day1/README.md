# D06 丢掉的一次加法

第 2 周 · 第 1 天 · 约 60 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-2-周)

[上一天：等齐两份结果再出账](../../Week1/Day5/README.md) · [课程目录](../../README.md) · [下一天：把检查和扣款锁在一起](../Day2/README.md)

> **先预测**　初值为 0。A 和 B 都先读出旧值，然后各加 1 写回。最后是 1 还是 2？

## 开始前

使用 `static async Task Main()`。昨天两人各算各的，今天让他们共同更新“已处理笔数”。两段代码分开运行。

写好后，从仓库根目录运行 [RaceConditionLab](RaceConditionLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week2/Day1/RaceConditionLab.csproj
```

## 把一次加一拆成三步

**共享**是两段工作都能碰到同一份数据。`count++` 在纸上要分成读旧值、算新值、写回三步。结果会因这些步骤的穿插而改变，这种问题叫竞态条件。

1. 先不启动任务。假设两个人各处理完一笔，准备给同一个计数器加一。这段代码刻意安排了一个可能的顺序。

```csharp
int count = 0;
int oldA = count;
int oldB = count;
count = oldA + 1;
count = oldB + 1;
Console.WriteLine(count);
```

2. 另起一轮，改成两个真正的任务。`Add` 是 `Main` 中的局部函数。两次调用都访问它外面的同一个 `count`。`Task.Run(Add)` 把 `Add` 交给线程池执行。这里没有写 `Add()`，因为括号会让调用立即发生。

```csharp
int count = 0;
void Add() { for (int i = 0; i < 100_000; i++) count++; }
await Task.WhenAll(Task.Run(Add), Task.Run(Add));
Console.WriteLine(count);
```

3. 重跑几次。不要在循环里打印。再单独运行第一段，把 `int oldB = count;` 移到 `count = oldA + 1;` 后。用四列记录每一步的 `oldA`、`oldB`、`count` 和执行的语句。

**自己验证**　先不增加循环次数。只用两次加一画出一种不会丢更新的顺序。与第一段相比，要改变谁的哪次读取？

**想一想**　比较两种写法。甲先用两次 `Task.Run(Add)` 创建 `a`、`b`，再 `await a; await b;`。乙连续写两次 `await Task.Run(Add);`。哪种仍可能丢更新？指出第二次 `Add` 最早能在什么时候启动。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　按原顺序，A 和 B 都写回 1。把 `oldB` 移到 A 写回后，结果变成 2。真实任务总共尝试加 200000 次，最终数字可能偏小。即使几次都得到 200000，也要能用第一段解释一次丢更新。

**参考思路**　甲在第一次等待前就启动了两项，读写仍能交错。乙等第一项结束才启动第二项，这两个 `Add` 不再重叠。若要保留重叠执行的机会，下一课会给共享更新加锁。

</details>

[上一天：等齐两份结果再出账](../../Week1/Day5/README.md) · [课程目录](../../README.md) · [下一天：把检查和扣款锁在一起](../Day2/README.md)
