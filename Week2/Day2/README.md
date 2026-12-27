# D07 把检查和扣款锁在一起

第 2 周 · 第 2 天 · 约 75 分钟 · [学习约定](../../Disrupt学习计划.md) · [按需阅读](../../阅读资料.md#第-2-周)

[上一天：丢掉的一次加法](../Day1/README.md) · [课程目录](../../README.md) · [下一天：原子操作](../Day3/README.md)

两张订单共用一张储值卡。昨天的问题是笔数少了，今天更严重，两个收银员可能都判断余额够用。你要找出必须一起保护的几句话。

> **先预测**　余额 100 分，两笔订单各扣 80 分。钱不够就拒绝，不能透支。把两笔订单叫作 A 和 B。写出所有允许的“扣 A、扣 B、最终余额”组合。仅凭提交顺序能确定谁成功吗？

## 开始前

使用 `static async Task Main()`。第一轮在 [D06 的双任务计数](../Day1/README.md) 上改，第二轮从空方法体写起。

写好后，从仓库根目录运行 [SharedStateLab](SharedStateLab.csproj)（[项目入口](Program.cs)）。

```powershell
dotnet run -c Release --project ./Week2/Day2/SharedStateLab.csproj
```

## 1. 先修计数器

在局部函数 `Add` 外创建一次 `var gate = new object();`，把 `count++;` 换成 `lock (gate) { count++; }`。两个任务必须使用同一个 `gate`。同一时刻，只有一个线程能进入这把锁保护的代码段，称为**临界区**。

再想一个错误版本。在每次加一时都 `new object()`，两个任务还会争同一把锁吗？只需在纸上判断。

## 2. 先找出错误，再修扣款

下面故意省去了锁。**先在纸上画顺序，修好后再运行。** 设 A 和 B 均已通过余额检查，接下来 A 先扣完、B 再扣，余额会怎样？

```csharp
int balance = 100;
var gate = new object();

int Debit(int amount)
{
    if (balance < amount) return 0;
    balance -= amount;
    return amount;
}

int[] paid = await Task.WhenAll(
    Task.Run(() => Debit(80)),
    Task.Run(() => Debit(80)));
Console.WriteLine($"扣款 {paid[0]}、{paid[1]}，余额 {balance}");
```

自己给 `Debit` 加一次 `lock (gate)`。把 `await` 留在锁外。两项都结束后核对两条规则，余额不能为负，且 `paid[0] + paid[1] + balance` 应等于初始余额。

## 3. 改一个边界

每轮都重新创建余额和两项任务，分别试初始余额 79、80、160 分。记录成功笔数、实扣总额、余额。哪些结果与谁先执行无关？

**想一想**　若只把 `balance -= amount;` 放进锁里，两人都在锁外通过了检查。此时依次执行减法，能保证余额非负吗？请写出你选择的临界区。

<details>
<summary>做完再展开，核对实验和思考题</summary>

**过关**　同一把锁保护计数后得到 200000。初始余额 100 时成功一笔，剩 20，任一人都可能先成功。79、80、160 分分别成功 0、1、2 笔，余额分别为 79、0、0。

**参考思路**　先在锁外检查，两人都可能看到 100，然后依次扣到 20 和 -60。把 `Debit` 内检查、扣款和返回结果三句都放进同一个 `lock (gate) { ... }`。下一人进入时会重新检查扣完后的余额。每次都新建锁对象则无法互斥。

</details>

[上一天：丢掉的一次加法](../Day1/README.md) · [课程目录](../../README.md) · [下一天：原子操作](../Day3/README.md)
