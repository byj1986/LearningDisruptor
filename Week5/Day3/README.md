# D23 两种批次

第 5 周 · 第 3 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-5-周)

[上一天：保留值还是保留引用](../Day2/README.md) · [课程目录](../../README.md) · [下一天：让环确定地变满](../Day4/README.md)

> **先预测**　从序号 0 起发 10 笔，每次申请 4 个号，最后一次只拿剩余的数量。先写出生产者每次申请的区间。处理器收到 `endOfBatch == true` 的次数一定等于申请次数吗？

## 开始前

把[最小程序](../../Week4/Day2/README.md)放入 [Program.cs](Program.cs)，容量改成 8。这节课只处理能直接赋值的正常输入。先复习[填充失败的约定](../../Week4/Day5/README.md)，不要让批量操作掩盖半成品。

写好后，从仓库根目录运行 [BatchingLab](BatchingLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week5/Day3/BatchingLab.csproj
```

## 分别统计生产批和消费批

生产者为少做几次申请，可以一次拿一段连续号码。消费者醒来时可能已经积了好几段，它会根据当时能处理的范围分批。因此回调的 `endOfBatch` 不表示“生产者发的那一包结束了”。

```csharp
const int total = 10, size = 4;
for (int sent = 0; sent < total; sent += size)
{
    int n = Math.Min(size, total - sent);
    long hi = ring.Next(n);
    long lo = hi - n + 1;
    try
    {
        for (long s = lo; s <= hi; s++)
        {
            ring[s].Id = s;
            ring[s].Amount = 100;
        }
    }
    finally { ring.Publish(lo, hi); }
}
```

1. 用片段替换外层 `try` 内的单条发布。`Next(n)` 返回最后一个号 `hi`，两端都包含。先写下每批第一个号 `lo`。每次申请数量必须在 1 到环容量之间。
2. 在回调里累计当前消费批的条数，遇到 `endOfBatch` 为真就记下长度并清零。分别用 `size = 1` 和 `4` 跑几轮，核对所有长度之和。额外记录每个消费批的最后序号。即使这次边界都一样，也不能推断生产者能控制回调批次。
3. 只在纸上推演申请序号 4～7 后，写序号 5 时抛错且不再填写 6、7。若可能抛错，要先把整段所有槽位标为未填好，再逐个填写、逐个标为完整，最后交出整个已申请区间。按 [D20 的 `Filled` 约定](../../Week4/Day5/README.md) 写出 4～7 的四个标记。

**想一想**　假设某次日志中只有序号 3、7、9 的 `endOfBatch` 为真。如果只在为真时执行 `count++`，最后会记成几笔？怎样同时统计总笔数和每个消费批的长度？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　`size = 4` 时生产区间为 0～3、4～7、8～9。两种 `size` 下总笔数都是 10、编号和都是 45，消费批长度之和也是 10。比较的是总数，分批边界不要求一致。纸上失败轮中，序号 4～7 的 `Filled` 依次为真、假、假、假，未开始的两格也要保持未完成状态。

**参考思路**　只会数到 3 个消费批。每次回调都要增加总笔数和当前批长度，到批尾才记录长度并将当前批长度清零。这次长度为 4、4、2。另一轮可能有不同的分批方式。

</details>

[上一天：保留值还是保留引用](../Day2/README.md) · [课程目录](../../README.md) · [下一天：让环确定地变满](../Day4/README.md)
