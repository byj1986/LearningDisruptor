internal static partial class Program
{
    private static void CoreConcepts()
    {
        // 并发、并行、异步的区别。
        // 并发：同一时间段内处理多个任务
        // 并行：同一时刻处理多个任务
        // 异步：发起操作后不阻塞当前线程，等操作完成后再继续后续逻辑

        // Thread、线程池、Task、await 的关系；Join 与等待任务。
        // Thread：托管线程对象，可以手动新建，启动、停止、等待
        // 线程池：线程池是线程的容器，线程池中的线程是托管线程
        // Task：任务是线程的封装，任务是异步操作的封装
        // await：等待任务完成，非阻塞
        // Join：等待线程完成，阻塞
    }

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
}
