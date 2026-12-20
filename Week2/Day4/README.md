# 第 5 周｜一次交几笔

[课程目录](../../README.md) · [学习约定](../../Disrupt学习计划.md) · [第 5 周阅读](../../阅读资料.md#第-5-周)

## 开始前

把[最小程序](../Day1/README.md#d17-第一次真正发布)放入 [Program.cs](Program.cs)，容量改成 8。这节课只处理能直接赋值的正常输入。先复习[填充失败的约定](../Day2/README.md#d20-填到一半出错)，不要让批量操作掩盖半成品。

从仓库根目录运行 [BatchingLab](BatchingLab.csproj)：

```powershell
dotnet run -c Release --project ./Week2/Day4/BatchingLab.csproj
```

## D23 两种批次

第 5 周 · 第 3 天 · 约 75 分钟 · [开始前](#开始前) · [项目入口](Program.cs) · [按需阅读](../../阅读资料.md#第-5-周)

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
2. 在回调里累计当前消费批的条数，遇到 `endOfBatch` 为真就记下长度并清零。分别用 `size = 1` 和 `4` 跑几轮，核对所有长度之和。
3. 纸上推演第 2 格填充失败。若可能抛错，要先把整段所有槽位标为未填好，再逐个填写、逐个标为完整，最后交出整个已申请区间。列出未开始的格子会被怎样识别。

**过关**：大小为 4 的生产批是 0～3、4～7、8～9，共 10 笔，编号和 45。消费批长度相加也是 10，不要求分法与生产批不同或相同。

**想一想：只在 endOfBatch 为真时才统计这一笔，可以得到总笔数吗？**

<details>
<summary>先自己回答，再展开</summary>

不能。那样数的是回调批次。应对每条累计，批尾可以用来一次性提交本地汇总，但不代表业务事务结束。

</details>

[上一天](../../Week2/Day3/README.md#d22-保留值还是保留引用) · [目录](../../README.md) · [下一天：让环确定地变满](../../Week2/Day5/README.md#d24-让环确定地变满)
