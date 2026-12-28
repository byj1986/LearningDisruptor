# D01 第一张账单

第 1 周 · 第 1 天 · 约 45 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-1-周)

[课程目录](../../README.md) · [下一天：把计算交给线程](../Day2/README.md)

收银台刚收到四笔订单。顾客等着看合计，程序什么时候才可以打印小票？今天先写一份能手算验证的程序。后面换成线程、任务或队列，都要拿它来对账。

> **先预测**　金额依次为 100、200、50、150 分。如果小票只打印一次合计，它应该显示多少？加完第二笔时，程序里的累计金额又是多少？

## 开始前

在 [Program.cs](Program.cs) 中使用 `static void Main()`。本页代码都写在 `Main` 的花括号内。只需一个空方法体，入口写法见[写第一段程序](../../Disrupt学习计划.md#写第一段程序)。

写好后，从仓库根目录运行 [ConcurrencyLab](ConcurrencyLab.csproj)。

```powershell
dotnet run -c Release --project ./Week1/Day1/ConcurrencyLab.csproj
```

## 1. 先在纸上记账

所有金额都用整数分。数组从下标 0 开始，第一笔的业务编号是 10。先填完最后一列，再碰键盘。

| 数组下标 | 订单编号 | 本笔金额（分） | 加完这笔的累计金额（分） |
| ---: | ---: | ------: | -----------: |
| 0    | 10   | 100     | 100          |
| 1    | 11   | 200     | 300          |
| 2    | 12   | 50      | 350          |
| 3    | 13   | 150     | 500          |

## 2. 写一个会返回合计的方法

`Sum` 是写在 `Main` 里面的局部函数。`int[]` 表示一组整数，`long` 用来存累计值。读代码时先从 `Console.WriteLine("A 开始记账");` 往下走，遇到 `Sum(amounts)` 再进入函数。

```csharp
static long Sum(int[] amounts)
{
    long total = 0;
    foreach (int amount in amounts)
    {
        total += amount;
    }
    return total;
}

int[] amounts = { 100, 200, 50, 150 };
Console.WriteLine("A 开始记账");
long result = Sum(amounts);
Console.WriteLine($"B 小票合计 {result} 分");
```

把 `Console.WriteLine($"本笔 {amount}，累计 {total}");` 临时放在 `total += amount;` 后、循环体内。再运行一次，把 A、四次累计、B 按实际顺序写在纸上。

**想一想**　假设你在第二次循环后暂停程序，刚看到“本笔 200，累计 300”。此时 `long result = Sum(amounts);` 这句执行完了吗？B 能打印出 300 分吗？请把“打印 B”“执行 `return total`”“给 `result` 赋值”按实际顺序排列。

## 3. 合上例子改输入

去掉临时日志。先试只有一笔的 `int[] amounts = { 70 };`，再试没有订单的 `int[] amounts = { };`。每轮都先写下预期。最后恢复四笔输入，保留手算表和 `Sum`，下一课还会用到。

做完再展开，核对实验和思考题

**过关**　四个累计值依次为 100、300、350、500。A 在循环前，B 在循环后。单笔结果是 70，空数组结果是 0。

**参考思路**　正在执行代码的一条路线叫**线程**。本例中，执行 `Main` 的线程进入 `Sum` 后，先跑完循环。加完第二笔时，300 是函数内的中间值，给 `result` 的赋值尚未完成。函数执行 `return total`，调用处才把 500 赋给 `result`，随后打印 B。普通的**同步调用**本身就保证这个先后顺序。

明天把计算交给另一条线程。到时，启动计算和拿到结果就分成了两步。

[课程目录](../../README.md) · [下一天：把计算交给线程](../Day2/README.md)
