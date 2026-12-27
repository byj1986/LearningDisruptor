internal static partial class Program
{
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
}
