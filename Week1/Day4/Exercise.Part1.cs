internal static partial class Program
{
    /// <summary>
    /// 75～105分钟：边界与对照
    /// 分别做Sleep与Delay小实验：
    /// Sleep(500)前后打印；
    /// 再启动Delay(500)，立刻打印主流程标记，
    /// 最后await。
    /// 随后在Task中抛出一个已知异常，确认等待方能收到它。
    /// </summary>
    /// <returns></returns>
    private static async Task AccumulateCompareV4()
    {
        try
        {
            Console.WriteLine("主流程：开始");
            Console.WriteLine("主流程：Sleep 已启动");
            Thread.Sleep(500);
            Console.WriteLine("Sleep(500)完成");
            Task delay = Task.Delay(500);
            Console.WriteLine("主流程：Delay 已启动，尚未 await");
            await delay;
            Console.WriteLine("主流程：Delay 已 await");
            await Task.Run(ThrowException);
            Console.WriteLine("Task.Run(ThrowException)完成");
        }
        catch (Exception e)
        {
            Console.WriteLine($"异常：{e.Message}");
        }
    }

    private static void ThrowException()
    {
        throw new Exception("测试异常");
    }
}
