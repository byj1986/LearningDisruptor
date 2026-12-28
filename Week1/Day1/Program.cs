internal static class Program
{
    private static void Main()
    {
        static long Sum(int[] amounts)
        {
            long total = 0;
            foreach (int amount in amounts)
            {
                total += amount;
                // Console.WriteLine($"本笔 {amount}，累计 {total}");
            }
            return total;
        }
        // 先预测，纸打印一次合计，应该显示100+200+50+150=500，加完第二笔，累计的金额是300

        int[] amounts = [100, 200, 50, 150];
        Console.WriteLine("A 开始记账");
        long result = Sum(amounts);
        Console.WriteLine($"B 小票合计 {result} 分");

        // 想一想　
        // 假设你在第二次循环后暂停程序，刚看到“本笔 200，累计 300”。
        // 此时 long result = Sum(amounts); 这句执行完了吗？B 能打印出 300 分吗？没有执行完，B不能打印出300分
        // 请把“打印 B”“执行 return total”“给 result 赋值”按实际顺序排列。
        // A 开始记账
        // 本笔 100，累计 100
        // 本笔 200，累计 300
        // 本笔 50，累计 350
        // 本笔 150，累计 500
        // B 小票合计 500 分

        // 去掉临时日志
        // int[] amounts = [70];
        // A 开始记账
        // B 小票合计 70 分

        // int[] amounts = [];
        // A 开始记账
        // B 小票合计 0 分
    }

}
