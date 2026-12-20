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
    /// 30~50分钟
    /// 把同一计算交给一个Thread，主流程在启动后打印一条标记，再Join。重复3次；
    /// 保证工作结果一致，观察两条流程标记的先后。
    /// </summary>
    /// <returns></returns>
    private static void AccumulateCompareV2()
    {
        for (int round = 1; round <= 3; round++)
        {
            long sum = 0;
            Console.WriteLine($"[第{round}次][主流程 {Environment.CurrentManagedThreadId}] 准备启动工作线程");

            Thread worker = new Thread(() =>
            {
                Console.WriteLine($"[第{round}次][工作线程 {Environment.CurrentManagedThreadId}] 开始计算");
                sum = AccumulateCore(1, 100000);
                Console.WriteLine($"[第{round}次][工作线程 {Environment.CurrentManagedThreadId}] 计算完成，结果={sum}");
            });

            worker.Start();
            // 关键观察点：启动后、Join 前，主流程立刻打印一条标记
            Console.WriteLine($"[第{round}次][主流程 {Environment.CurrentManagedThreadId}] 已启动工作线程，准备 Join");

            worker.Join();
            Console.WriteLine($"[第{round}次][主流程 {Environment.CurrentManagedThreadId}] Join 完成，结果={sum}\n");
        }
    }
}
