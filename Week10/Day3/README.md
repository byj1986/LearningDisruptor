# D48 从单笔到尾延迟

第 10 周 · 第 3 天 · 约 90 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-10-周)

[上一天：速度的资源成本](../Day2/README.md) · [课程目录](../../README.md) · [下一天：匀速和突发](../Day4/README.md)

> **先预测**　把 1～100 毫秒这 100 个样本中最大的 100 改为 10000。按从小到大第 99 个值取 P99，P99 和最大值分别会怎样变化？

## 开始前

从[第 46 天](../Day1/README.md)复制两个版本到 [Program.cs](Program.cs)。本次使用独立的延迟实验，不把采样轮当成无采样吞吐量。只用一个进程内的 `Stopwatch` 时间戳，输入编号唯一且连续。

写好后，从仓库根目录运行 [LatencyBenchmark](LatencyBenchmark.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week10/Day3/LatencyBenchmark.csproj
```

## 先手算 P99，再测实际延迟

平均值会藏起极慢的少数订单。把每笔从首次尝试到业务完成的时间从小到大排好。P99 表示至少 99% 的样本不超过这个值，不是“最慢 1% 的平均值”。

1. 把 D46 标量 `finish` 改名为 `lastFinish`，提前分配 `attempt` 和 `finish` 两个长度为 `n` 的 `long[]` 数组，按**业务编号**索引。生产者在第一次申请或写入之前记 `attempt[id]`，重试不覆盖。消费者在 `Apply` 后记 `finish[id]`。写完末笔时间戳再发完成通知。
2. 在单读者里用下一个预期编号检查重复、漏单和乱序，另查笔数为 `n`。确认时间齐全且完成不早于尝试。全部停止写入后用 `Stopwatch.GetElapsedTime(attempt[i], finish[i]).TotalMilliseconds` 转成毫秒。保留原数组的编号顺序，用 `var sorted = durations.ToArray(); Array.Sort(sorted);` 排序毫秒值的副本。下面函数的参数 `p` 取 0 到 1 之间的比例，不含 0。

```csharp
static double Percentile(double[] sorted, double p)
{
    if (sorted.Length == 0 || !(p > 0 && p <= 1))
        throw new ArgumentOutOfRangeException();
    int index = (int)Math.Ceiling(p * sorted.Length) - 1;
    return sorted[index];
}
```

3. 先用 `double[]` 保存 1～100 的整数毫秒做手工测试，再把第 100 个改成 10000。对实际输入记录样本量、P50、P95、P99、最大值，每轮分开算。传入 `0.99` 而非 `99`。至少采集 10000 笔，少量样本只验证公式。

**想一想**　某笔订单首次尝试时为 0 ms，等到 8 ms 才写入成功，10 ms 完成记账。若从写入成功才计时，会报告多少毫秒？按本课的口径呢？漏掉的时间发生在哪里？

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　手工样本改动前后 P50、P95、P99 均为 50、95、99 ms，最大值由 100 变为 10000 ms。实测每轮必须有 `n` 个完整样本。空输入报告无样本，不能把缺失时间填成 0。

**参考思路**　从写入成功算只有 2 ms，从首次尝试算是 10 ms。漏掉的 8 ms 是写入前等空位的时间。首次尝试之前还可能有发送者迟到，下一课用计划时刻测这段时间。

</details>

[上一天：速度的资源成本](../Day2/README.md) · [课程目录](../../README.md) · [下一天：匀速和突发](../Day4/README.md)
