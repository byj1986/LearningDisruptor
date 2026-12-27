internal static partial class Program
{
    //0 for false, 1 for true.
    private static int usingResource = 0;

    private const int numThreadIterations = 5;
    private const int numThreads = 10;

    /// <summary>
    /// 示例代码
    /// 10个线程，每个线程需要执行5次UseResource，然后等待1秒
    /// </summary>
    private static void InterlockedExchangeSample()
    {
        Thread myThread;
        Random rnd = new Random();

        for (int i = 0; i < numThreads; i++)
        {
            myThread = new Thread(MyThreadProc)
            {
                Name = $"Thread{i + 1}"
            };

            //Wait a random amount of time before starting next thread.
            Thread.Sleep(rnd.Next(0, 1000));
            myThread.Start();
        }
    }

    private static void MyThreadProc()
    {
        for (int i = 0; i < numThreadIterations; i++)
        {
            UseResource();

            //Wait 1 second before next attempt.
            Thread.Sleep(1000);
        }
    }

    //A simple method that denies reentrancy.
    static bool UseResource()
    {
        //0 indicates that the method is not in use.
        if (0 == Interlocked.Exchange(ref usingResource, 1))
        {
            Console.WriteLine("{0} acquired the lock", Thread.CurrentThread.Name);

            //Code to access a resource that is not thread safe would go here.

            //Simulate some work
            Thread.Sleep(500);

            Console.WriteLine("{0} exiting lock", Thread.CurrentThread.Name);

            //Release the lock
            Interlocked.Exchange(ref usingResource, 0);
            return true;
        }
        else
        {
            Console.WriteLine("   {0} was denied the lock", Thread.CurrentThread.Name);
            return false;
        }
    }

    /// <summary>
    /// 非常经典的CAS自旋循环实现
    /// CAS: Compare And Swap
    /// 线程安全地把 sharedMax 更新为 Math.Max(sharedMax, newValue)
    /// </summary>
    /// <param name="sharedMax">共享的变量</param>
    /// <param name="newValue">新的值</param>
    static void UpdateMax(ref int sharedMax, int newValue)
    {
        int current;
        do
        {
            // 1. 读取当前快照
            current = Volatile.Read(ref sharedMax);
            if (newValue <= current)
                return; // 不需要更新，直接退出

            // 2. 尝试把 sharedMax 从 current 改成 newValue
            // 如果这期间有别的线程改过 sharedMax，CompareExchange 会发现值不再等于 current，
            // 不会覆盖别人的结果，并返回最新值，循环自动重来一次
        } while (Interlocked.CompareExchange(ref sharedMax, newValue, current) != current);
    }

    /// <summary>
    /// 因为 CompareExchange 失败时会顺便把地址里此刻的最新值返回出来
    /// 所以实战中（包括很多 Disruptor / .NET 源码里）经常会写成这样
    /// 连失败后的下一次 Volatile.Read 都省了
    /// </summary>
    /// <param name="sharedMax"></param>
    /// <param name="newValue"></param>
    static void UpdateMaxV2(ref int sharedMax, int newValue)
    {
        int current = Volatile.Read(ref sharedMax);
        while (newValue > current)
        {
            int observed = Interlocked.CompareExchange(ref sharedMax, newValue, current);
            if (observed == current)
                return;

            current = observed;
        }
    }

    public readonly struct BigOrder
    {
        public long OrderId { get; init; }
        public decimal Price { get; init; }
        public int Quantity { get; init; }
    }

    /// <summary>
    /// 定义：参数前加 in
    /// </summary>
    /// <param name="order"></param>
    /// <returns></returns>
    static decimal CalcAmount(in BigOrder order)
    {
        // order.Price = 100m; // ❌ 编译报错：无法给 readonly 变量赋值
        return order.Price * order.Quantity; // ✅ 直接通过地址读取，零拷贝
    }

    /// <summary>
    /// in的主要作用是，保证保证方法体里不能改结构的各种属性，包括它自己
    /// 注意，如果是类类型，只能保证方法体里不能把变量指向新对象，不能保证方法体里不改属性
    /// </summary>
    static void InUseage()
    {
        // 调用方式：
        var myOrder = new BigOrder { OrderId = 1, Price = 10.5m, Quantity = 100 };
        var a = CalcAmount(in myOrder); // ✅ 显式写 in（推荐，意图清晰）
        var b = CalcAmount(myOrder);    // ✅ 也可以省略 in（和 ref/out 不同，编译器允许省略）
        var c = CalcAmount(new BigOrder { Price = 5, Quantity = 2 }); // ✅ 甚至能直接传临时值
    }

    // 乐观锁Optimistic Locking
    //      每次访问共享资源时，都认为别人会改
    // 悲观锁Pessimistic Locking
    //      每次访问共享资源时，都认为别人会改
}
