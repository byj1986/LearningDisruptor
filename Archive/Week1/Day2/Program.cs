internal static partial class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        AccumulateCompareV2();

        #region Part1 使用线程和线程处理
        // 创建和启动新线程；Join等待线程结束；Sleep暂停当前线程。暂不读旧版Thread.Abort内容。
        #region new/sleep
        // ThreadCreateAndLaunch();
        #endregion

        #region Join
        // ThreadJoin();
        #endregion

        #region SleepForever
        // SleepForever();
        #endregion

        #region ExecuteInForeground
        // ExecuteInForeground();
        #endregion
        #endregion
    }
}
