internal static partial class Program
{
    /// <summary>
    /// 计算start到end之和
    /// </summary>
    /// <param name="start">开始值</param>
    /// <param name="end">结束值</param>
    /// <returns>和</returns>
    private static long AccumulateCore(int start, int end)
    {
        long sum = 0;
        for (int i = start; i <= end; i++)
        {
            sum += i;
        }
        return sum;
    }

    /// <summary>
    /// 让主流程同步计算1到100000之和，打印开始、结束、线程编号、结果，保留为参考。
    /// </summary>
    private static long AccumulateSync(string name = "主流程")
    {
        System.Console.WriteLine($"开始计算1到100000之和");
        System.Console.WriteLine($"线程编号：{Thread.CurrentThread.ManagedThreadId}，名称：{name}");
        long sum = AccumulateCore(0, 100000);
        System.Console.WriteLine($"结束计算1到100000之和，结果：{sum}");
        return sum;
    }

    /// <summary>
    /// 50～75分钟
    /// 把同一计算改为Task.Run；
    /// 先等待一个任务，再同时启动两个独立任务并等待全部完成。结果分别保存，避免此时引入共享累加器。
    /// </summary>
    /// <returns></returns>
    private static async Task AccumulateCompareV3()
    {
        Task<long> task1 = Task.Run(() => AccumulateSync("任务1"));
        long sum1 = await task1;
        Console.WriteLine($"任务1完成，结果={sum1}");
        Task<long> task2 = Task.Run(() => AccumulateSync("任务2"));
        Task<long> task3 = Task.Run(() => AccumulateSync("任务3"));

        long[] results = await Task.WhenAll(task2, task3);
        Console.WriteLine($"任务2和任务3完成，结果={results[0]}和{results[1]}");
    }
}
