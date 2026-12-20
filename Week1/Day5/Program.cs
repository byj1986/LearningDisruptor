internal static partial class Program
{
    private static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        await AccumulateCompareV5();
        // await AccumulateCompare();
        // await AcceptanceChecklist();
    }
}
