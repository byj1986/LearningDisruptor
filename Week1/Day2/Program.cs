using System;
using System.Threading.Tasks;

public class Account
{
    // Use `object` in versions earlier than C# 13
    // private readonly object _balanceLock = new object();
    private readonly Lock _balanceLock = new Lock();
    private decimal _balance;

    public Account(decimal initialBalance) => _balance = initialBalance;

    /// <summary>
    /// 取
    /// </summary>
    /// <param name="amount">取款金额</param>
    /// <returns>取款金额</returns>
    /// <exception cref="ArgumentOutOfRangeException">取款金额不能为负数</exception>
    public decimal Debit(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The debit amount cannot be negative.");
        }
        // using (_balanceLock.EnterScope())
        // {
        // }


        // object __lockObj = _balanceLock;
        // bool __lockWasTaken = false;
        // try
        // {
        //     System.Threading.Monitor.Enter(__lockObj, ref __lockWasTaken);
        //     // Your code...
        // }
        // finally
        // {
        //     if (__lockWasTaken) System.Threading.Monitor.Exit(__lockObj);
        // }

        decimal appliedAmount = 0;
        lock (_balanceLock)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
                appliedAmount = amount;
            }
        }
        return appliedAmount;
    }

    /// <summary>
    /// 存
    /// </summary>
    /// <param name="amount">存款金额</param>
    /// <exception cref="ArgumentOutOfRangeException">存款金额不能为负数</exception>
    public void Credit(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "The credit amount cannot be negative.");
        }

        lock (_balanceLock)
        {
            _balance += amount;
        }
    }

    /// <summary>
    /// 获取余额
    /// </summary>
    /// <returns>余额</returns>
    public decimal GetBalance()
    {
        lock (_balanceLock)
        {
            return _balance;
        }
    }
}

internal static partial class Program
{
    static async Task Main()
    {
        //准则：
        // 避免将以下实例用作锁对象
        // this，因为调用方也可能锁定 this。
        // Type 实例，因为它们可能由 typeof 运算符或反射获取。
        // 字符串实例，包括字符串文本，因为它们可能是驻留字符串。

        StringInternSample();

        // 创建账户并初始化余额为1000
        var account = new Account(1000);
        // 创建100个任务
        var tasks = new Task[100];
        // 循环创建100个任务
        for (int i = 0; i < tasks.Length; i++)
        {
            // 创建任务
            tasks[i] = Task.Run(() => Update(account));
            // 等待所有任务完成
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