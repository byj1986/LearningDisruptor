# D48 从单笔到尾延迟

第 10 周 · 第 3 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-10-周)

[上一天：速度的资源成本](../Day2/README.md) · [课程目录](../../README.md) · [下一天：匀速和突发](../Day4/README.md)

## 开始前

从[第 46 天](../Day1/README.md)复制两个版本到 [Program.cs](Program.cs)。本次使用独立的延迟实验，不把采样轮当成无采样吞吐量。只用一个进程内的 `Stopwatch` 时间戳，输入编号唯一且连续。

从仓库根目录运行 [LatencyBenchmark](LatencyBenchmark.csproj)（[项目入口](Program.cs)）：

```powershell
dotnet run -c Release --project ./Week10/Day3/LatencyBenchmark.csproj
```

## 今日实验

平均值会藏起极慢的少数订单。把每笔从首次尝试到业务完成的时间从小到大排好。P99 表示至少 99% 的样本不超过这个值，不是“最慢 1% 的平均值”。

1. 提前分配两个长度为 `n` 的 `long[]` 数组，按**业务编号**索引。生产者在第一次申请或写入之前记 `attempt[id]`，重试不覆盖。消费者在 `Apply` 后记 `finish[id]`。写完末笔时间戳再发完成通知。
2. 确认每个编号恰好到达一次，时间齐全且完成不早于尝试。全部停止写入后用 `Stopwatch.GetElapsedTime(attempt[i], finish[i]).TotalMilliseconds` 转成毫秒。用数组副本排序。

```csharp
static double Percentile(double[] sorted, double p)
{
    if (sorted.Length == 0 || !(p > 0 && p <= 1))
        throw new ArgumentOutOfRangeException();
    int index = (int)Math.Ceiling(p * sorted.Length) - 1;
    return sorted[index];
}
```

3. 用 1～100 的整数毫秒做手工测试，再把第 100 个改成 10000。对实际输入记录样本量、P50、P95、P99、最大值，每轮分开算。传入 `0.99` 而非 `99`。至少采集 10000 笔，少量样本只验证公式。

**过关**：手工样本改动前后 P99 都为 99，最大值从 100 到 10000。实际每轮有 `n` 个完整样本。若一笔都没有，报告无样本，不填零。不要用环下标存历史。

**想一想：为什么提交成功后才开始计时可能美化结果？**

<details>
<summary>先自己回答，再展开</summary>

满环或满队列时，调用方可能先等很久才能交进去。首次尝试前记时间戳才能让这段等待进入本次口径，但它还没有计入发起之前的迟到。

</details>

[上一天：速度的资源成本](../Day2/README.md) · [课程目录](../../README.md) · [下一天：匀速和突发](../Day4/README.md)
