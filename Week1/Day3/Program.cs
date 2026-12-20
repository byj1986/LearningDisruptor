internal static partial class Program
{
    private static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        await AccumulateCompareV3();

        #region Part3 基于任务的异步编程
        // 阅读：基于任务的异步编程
        // https://learn.microsoft.com/zh-cn/dotnet/standard/parallel-programming/task-based-asynchronous-programming
        //TaskForEach();
        // TasksForWords();
        // CreateManualRunTask();
        // CreateTaskWithTaskRun();
        // CreateTaskWithTaskFactory();
        // CreateGenericTaskWithTaskFactory();
        // UnderstadingTaskOptions();
        // UnderstadingTaskCulture();
        // CreateContinuationTask();
        // CreateContinuationTaskV2();
        // CreateParentChildTasks();
        // CreateParentChildTasksV2();
        // UnderstandingWaitAll();
        #endregion

        #region Part4 托管线程池
        // 阅读：托管线程池
        // https://learn.microsoft.com/zh-cn/dotnet/standard/threading/the-managed-thread-pool
        // GetSetMaxThreads();
        #endregion
    }
}
