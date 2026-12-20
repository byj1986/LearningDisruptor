using System;
using System.Text;

internal static partial class Program
{
    /// <summary>
    /// 这个示例展示的是string.Intern方法的作用
    /// string s1 = "MyTest";这样的写法会使"MyTest"默认会被 CLR 自动放入字符串驻留池（Intern Pool）
    /// Program里写的避免使用字符串实例作为lock
    /// 原因是导致
    /// 1. 意外共享同一把锁
    ///     后果1：严重的性能下降
    ///     后果2：极难排查的死锁
    /// 2. 动态拼接的字符串：导致根本锁不住或内存泄漏
    ///     后果1：锁失效
    ///     后果2：驻留池中的字符串在进程退出前永远不会被GC回收
    /// </summary>
    static void StringInternSample()
    {
        // Sample for String.Intern(String)

        string s1 = new StringBuilder().Append("My").Append("Test").ToString();
        string s2 = new StringBuilder().Append("My").Append("Test").ToString();
        // string s1 = "MyTest";
        // string s2 = "MyTest";
        Console.WriteLine($"s1 == {s1}");
        Console.WriteLine($"s2 == {s2}");
        Console.WriteLine($"Are s1 and s2 equal in value? {s1 == s2}");
        Console.WriteLine($"Are s1 and s2 the same reference? {Object.ReferenceEquals(s1, s2)}");

        string i1 = String.Intern(s1);
        string i2 = String.Intern(s2);
        Console.WriteLine($"After interning:");
        Console.WriteLine($"  Are i1 and i2 equal in value? {i1 == i2}");
        Console.WriteLine($"  Are i1 and i2 the same reference? {Object.ReferenceEquals(i1, i2)}");
    }

    /*
    This example produces the following results:
    s1 == MyTest
    s2 == MyTest
    Are s1 and s2 equal in value? True
    Are s1 and s2 the same reference? False
    After interning:
      Are i1 and i2 equal in value? True
      Are i1 and i2 the same reference? True
    */
}
