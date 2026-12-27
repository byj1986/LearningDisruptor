# 旧实现存档

[返回新课表](../README.md) · [从第一课开始](../Week1/Day1/README.md)

这里保留了重新开始学习前写过的 8 个项目。目录按原来的周和天排列，内容对应当时的练习。新课表中的题目和输入已经调整，请用当天 README 的要求验收自己的答案。

| 原课程 | 练习内容 | 旧入口和同目录源码 |
| --- | --- | --- |
| 第 1 周第 1 天 | 同步求和 | [Program.cs](Week1/Day1/Program.cs) · [目录](Week1/Day1/) |
| 第 1 周第 2 天 | 线程、启动与等待 | [Program.cs](Week1/Day2/Program.cs) · [目录](Week1/Day2/) |
| 第 1 周第 3 天 | 任务和线程池 | [Program.cs](Week1/Day3/Program.cs) · [目录](Week1/Day3/) |
| 第 1 周第 4 天 | 异步等待和早餐示例 | [Program.cs](Week1/Day4/Program.cs) · [目录](Week1/Day4/) |
| 第 1 周第 5 天 | 多任务汇总 | [Program.cs](Week1/Day5/Program.cs) · [目录](Week1/Day5/) |
| 第 2 周第 2 天 | 账户、锁与字符串驻留 | [Program.cs](Week2/Day2/Program.cs) · [目录](Week2/Day2/) |
| 第 2 周第 3 天 | 原子交换 | [Program.cs](Week2/Day3/Program.cs) · [目录](Week2/Day3/) |
| 第 2 周第 4 天 | 互斥与等待句柄 | [Program.cs](Week2/Day4/Program.cs) · [目录](Week2/Day4/) |

每个目录保留原来的 `.csproj`，均未加入主解决方案。想复跑旧版第一天时，在仓库根目录执行下面的命令。

```powershell
dotnet run -c Release --project ./Archive/Week1/Day1/ConcurrencyLab.csproj
```

部分旧入口中保留了注释掉的示例调用。要查看这些实现，可以直接打开同目录的其他 `.cs` 文件。
