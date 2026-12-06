using System;
using System.Threading.Tasks;

internal static partial class Program
{
    static async Task Main()
    {
        //准则：
        // 避免将以下实例用作锁对象
        // this，因为调用方也可能锁定 this。
        // Type 实例，因为它们可能由 typeof 运算符或反射获取。
        // 字符串实例，包括字符串文本，因为它们可能是驻留字符串。

        // 驻留字符串示例
        // StringInternSample();

        // 操纵账户示例
        // await ManipulateAccount();

        // 互斥锁示例
        // InterlockedExchangeSample();

        // in使用示例
        // InUseage();

        #region WaitHandle 类和轻型同步类型
        WaitHandleSample();
        #endregion
    }

    static async Task ManipulateAccount()
    {
        // 创建账户并初始化余额为1000
        var account = new Account(1000);
        // 创建100个任务
        var tasks = new Task[100];
        // 循环创建100个任务
        for (int i = 0; i < tasks.Length; i++)
        {
            // 创建任务
            tasks[i] = Task.Run(() => Update(account));
        }
        // 等待所有任务完成
        await Task.WhenAll(tasks);
        // 获取账户余额
        Console.WriteLine($"Account's balance is {account.GetBalance()}");
        // 输出：Account's balance is 2000
    }

    /// <summary>
    /// 更新账户余额
    /// </summary>
    /// <param name="account">账户</param>
    static void Update(Account account)
    {
        // amounts的总和是10，调用100次，是1000
        // 加上初始余额1000，总共2000
        decimal[] amounts = [0, 2, -3, 6, -2, -1, 8, -5, 11, -6];
        foreach (var amount in amounts)
        {
            if (amount >= 0)
            {
                account.Credit(amount);
            }
            else
            {
                account.Debit(Math.Abs(amount));
            }
        }
    }
}
