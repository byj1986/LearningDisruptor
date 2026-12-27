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

    private static void AccumulateThread()
    {
        System.Console.WriteLine($"开始计算1到100000之和");
        System.Console.WriteLine($"线程编号：{Thread.CurrentThread.ManagedThreadId}");
        // long sum = AccumulateCore(0, 100000);
        Thread thread = new Thread(() =>
        {
            long sum = AccumulateCore(0, 100000);
            System.Console.WriteLine($"结束计算1到100000之和，结果：{sum}");
        });
        thread.Start();
        thread.Join();
    }

    private static async Task AccumulateTask()
    {
        System.Console.WriteLine($"开始计算1到100000之和");
        System.Console.WriteLine($"线程编号：{Thread.CurrentThread.ManagedThreadId}");
        await Task.Run(() =>
        {
            long sum = AccumulateCore(0, 100000);
            System.Console.WriteLine($"结束计算1到100000之和，结果：{sum}");
        });
    }


    /// <summary>
    /// 10~30分钟
    /// 谁负责执行工作，谁代表工作完成？写出同步计算、显式Thread、Task.Run三种方式各自的启动与等待办法。
    /// </summary>
    private static async Task AccumulateCompare()
    {
        AccumulateSync();

        AccumulateThread();

        await AccumulateTask();
    }

    /// <summary>
    /// 105～120分钟：验收与复盘
    /// 整理四个实验的事件顺序与耗时；
    /// 用自己的话回答本日问题。
    /// 保存结果和运行命令，再在Release下重跑一次，不据此给出性能排名
    /// </summary>
    private static async Task AccumulateCompareV5()
    {

    }

    private static async Task AcceptanceChecklist()
    {
        // 能解释 Task 是否等于线程、await 是否必然创建线程。
        // Task不等于线程，await并非必然创建线程。

        // 能区分阻塞与异步等待；程序不提前退出。
        // 阻塞指的是线程需要等待某个操作完成，才能继续执行后续代码。
        // 异步等待指的是线程不需要等待某个操作完成，就可以继续执行后续代码。
        // 程序不提前退出应该指的是需要把线程设置为前台线程

        // 三组场景均有实际记录；理论预期与实测结果分开填写。
        // 三组场景：①同步/Thread/Task 求和结果是否都为 5000050000；
        // ②两个独立 Task 用 WhenAll，主流程结束标记是否在两者都完成后；
        // ③Sleep/Delay 约 500ms，以及 await Task.Run 抛异常后等待方能否 catch。
        // 预测写进「预测」列，跑完再写「实际输出」；不要用实测回填预测。

        // 等待、失败与停止路径有明确结束方式；能说明本实验没有验证的范围。
        // 等待：Thread.Join / await / Task.WhenAll，主流程在工作完成后再继续。
        // 失败：Task 内抛异常，由 await 方 catch，有明确结束打印。
        // 停止：本练习靠 Main 自然结束，未使用 CancellationToken 取消。
        // 未验证：Abort、真正并行加速、线程池调参、取消令牌、共享可变状态竞态等。
    }
}
