internal static partial class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        #region Exercise
        Console.WriteLine("A：准备求和");
        // var result = AccumulateCore(1, 4);
        var result = AccumulateSync();
        Console.WriteLine($"B：得到 {result}");

        // AccumulateSync();
        // CoreConcepts();
        #endregion
    }
}
