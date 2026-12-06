internal static partial class Program
{
    #region WaitHandle 类和轻型同步类型
    // public abstract class WaitHandle : MarshalByRefObject, IDisposable
    //      Mutex
    //      Semaphore
    //      EventWaitHandle
    //          AutoResetEvent
    //          ManualResetEvent
    // 使用相同的同步基元实例来保护共享资源的访问。
    // 如果使用不同的同步基元实例来保护同一资源，则会绕过同步基元提供的保护。

    // Define an array with two AutoResetEvent WaitHandles.
    static WaitHandle[] waitHandles = new WaitHandle[]
    {
        new AutoResetEvent(false),
        new AutoResetEvent(false)
    };

    // Define a random number generator for testing.
    static Random r = new Random();

    static void WaitHandleSample()
    {
        // Queue up two tasks on two different threads;
        // wait until all tasks are completed.
        DateTime dt = DateTime.Now;
        Console.WriteLine("Main thread is waiting for BOTH tasks to complete.");
        ThreadPool.QueueUserWorkItem(new WaitCallback(DoTask), waitHandles[0]);
        ThreadPool.QueueUserWorkItem(new WaitCallback(DoTask), waitHandles[1]);
        WaitHandle.WaitAll(waitHandles);
        // The time shown below should match the longest task.
        Console.WriteLine($"Both tasks are completed (time waited={(DateTime.Now - dt).TotalMilliseconds})");

        // Queue up two tasks on two different threads;
        // wait until any task is completed.
        dt = DateTime.Now;
        Console.WriteLine();
        Console.WriteLine("The main thread is waiting for either task to complete.");
        ThreadPool.QueueUserWorkItem(new WaitCallback(DoTask), waitHandles[0]);
        ThreadPool.QueueUserWorkItem(new WaitCallback(DoTask), waitHandles[1]);
        int index = WaitHandle.WaitAny(waitHandles);
        // The time shown below should match the shortest task.
        Console.WriteLine($"Task {index + 1} finished first (time waited={(DateTime.Now - dt).TotalMilliseconds}).");
    }

    static void DoTask(Object? state)
    {
        AutoResetEvent are = (AutoResetEvent)state!;
        int time = 1000 * r.Next(2, 10);
        Console.WriteLine($"Performing a task for {time} milliseconds.");
        Thread.Sleep(time);
        are.Set();
    }

    #endregion

    // 对共享资源的访问同步

    // 线程交互或信号

    // Interlocked 类

    // SpinWait结构
}
