```

BenchmarkDotNet v0.15.8, macOS 27.2.1 (26B131) [Darwin 27.2.0]
Apple M3, 1 CPU, 8 logical and 8 physical cores
.NET SDK 10.0.102
  [Host]     : .NET 8.0.10 (8.0.10, 8.0.1024.46610), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 8.0.10 (8.0.10, 8.0.1024.46610), Arm64 RyuJIT armv8.0-a


```
| Method                        | Input                | Case                 | Char Count | Mean       | Error     | StdDev    | Allocated |
|------------------------------ |--------------------- |--------------------- |-----------:|-----------:|----------:|----------:|----------:|
| Calculate                     | Len08_Mod_Pow        | Len08_Mod_Pow        |          7 |  26.966 ns | 0.1286 ns | 0.1140 ns |         - |
| Calculate                     | Len08_Decimal_AddMul | Len08_Decimal_AddMul |          8 |  13.963 ns | 0.0378 ns | 0.0335 ns |         - |
| Calculate                     | Len08_Whitespace     | Len08_Whitespace     |          8 |  16.522 ns | 0.0306 ns | 0.0256 ns |         - |
| Calculate                     | Len16_Mod_Decimal    | Len16_Mod_Decimal    |         14 |  37.782 ns | 0.2046 ns | 0.1913 ns |         - |
| Calculate                     | Len16_Pow_Decimal    | Len16_Pow_Decimal    |         15 |  33.296 ns | 0.2388 ns | 0.1864 ns |         - |
| Calculate                     | Len16_Whitespace     | Len16_Whitespace     |         15 |  33.918 ns | 0.1563 ns | 0.1386 ns |         - |
| Calculate                     | Len64_Mixed_02       | Len64_Mixed_02       |         57 | 154.272 ns | 2.1433 ns | 2.0048 ns |         - |
| Calculate                     | Len64_Mixed_03       | Len64_Mixed_03       |         57 | 130.354 ns | 2.4138 ns | 2.2578 ns |         - |
| Calculate                     | Len64_Mixed_01       | Len64_Mixed_01       |         64 | 174.690 ns | 1.2486 ns | 1.1068 ns |         - |
| IsValidFormula                | Len08_Mod_Pow        | Len08_Mod_Pow        |          7 |  11.598 ns | 0.0826 ns | 0.0732 ns |         - |
| IsValidFormula                | Len08_Decimal_AddMul | Len08_Decimal_AddMul |          8 |   7.182 ns | 0.0198 ns | 0.0176 ns |         - |
| IsValidFormula                | Len08_Whitespace     | Len08_Whitespace     |          8 |   9.357 ns | 0.0344 ns | 0.0305 ns |         - |
| IsValidFormula                | Len16_Mod_Decimal    | Len16_Mod_Decimal    |         14 |  19.674 ns | 0.2431 ns | 0.2274 ns |         - |
| IsValidFormula                | Len16_Pow_Decimal    | Len16_Pow_Decimal    |         15 |  18.292 ns | 0.1244 ns | 0.1163 ns |         - |
| IsValidFormula                | Len16_Whitespace     | Len16_Whitespace     |         15 |  19.900 ns | 0.1600 ns | 0.1497 ns |         - |
| IsValidFormula                | Len64_Mixed_02       | Len64_Mixed_02       |         57 |  83.376 ns | 1.4946 ns | 1.3980 ns |         - |
| IsValidFormula                | Len64_Mixed_03       | Len64_Mixed_03       |         57 |  77.260 ns | 0.7014 ns | 0.5857 ns |         - |
| IsValidFormula                | Len64_Mixed_01       | Len64_Mixed_01       |         64 |  96.102 ns | 0.9698 ns | 0.9072 ns |         - |
| Calculate_With_IsValidFormula | Len08_Mod_Pow        | Len08_Mod_Pow        |          7 |  40.373 ns | 0.3572 ns | 0.3341 ns |         - |
| Calculate_With_IsValidFormula | Len08_Decimal_AddMul | Len08_Decimal_AddMul |          8 |  20.343 ns | 0.0432 ns | 0.0404 ns |         - |
| Calculate_With_IsValidFormula | Len08_Whitespace     | Len08_Whitespace     |          8 |  25.600 ns | 0.0560 ns | 0.0496 ns |         - |
| Calculate_With_IsValidFormula | Len16_Mod_Decimal    | Len16_Mod_Decimal    |         14 |  58.015 ns | 0.4032 ns | 0.3771 ns |         - |
| Calculate_With_IsValidFormula | Len16_Pow_Decimal    | Len16_Pow_Decimal    |         15 |  52.666 ns | 0.9085 ns | 0.8498 ns |         - |
| Calculate_With_IsValidFormula | Len16_Whitespace     | Len16_Whitespace     |         15 |  54.239 ns | 0.2492 ns | 0.2209 ns |         - |
| Calculate_With_IsValidFormula | Len64_Mixed_02       | Len64_Mixed_02       |         57 | 238.719 ns | 2.7885 ns | 2.6084 ns |         - |
| Calculate_With_IsValidFormula | Len64_Mixed_03       | Len64_Mixed_03       |         57 | 218.079 ns | 3.0340 ns | 2.6896 ns |         - |
| Calculate_With_IsValidFormula | Len64_Mixed_01       | Len64_Mixed_01       |         64 | 275.469 ns | 5.5425 ns | 5.6917 ns |         - |
