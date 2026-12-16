```

BenchmarkDotNet v0.15.8, macOS 27.2.1 (26B131) [Darwin 27.2.0]
Apple M3, 1 CPU, 8 logical and 8 physical cores
.NET SDK 10.0.102
  [Host]     : .NET 8.0.10 (8.0.10, 8.0.1024.46610), Arm64 RyuJIT armv8.0-a
  DefaultJob : .NET 8.0.10 (8.0.10, 8.0.1024.46610), Arm64 RyuJIT armv8.0-a


```
| Method                      | Input   | Case    | Char Count | Mean         | Error      | StdDev       | Gen0   | Gen1   | Allocated |
|---------------------------- |-------- |-------- |-----------:|-------------:|-----------:|-------------:|-------:|-------:|----------:|
| Calculate_FormulaCalculator | Len08_A | Len08_A |          8 |     13.59 ns |   0.029 ns |     0.025 ns |      - |      - |         - |
| Calculate_FormulaCalculator | Len08_B | Len08_B |          9 |     14.44 ns |   0.032 ns |     0.029 ns |      - |      - |         - |
| Calculate_FormulaCalculator | Len08_C | Len08_C |          9 |     14.13 ns |   0.004 ns |     0.004 ns |      - |      - |         - |
| Calculate_FormulaCalculator | Len16_A | Len16_A |         16 |     27.38 ns |   0.111 ns |     0.093 ns |      - |      - |         - |
| Calculate_FormulaCalculator | Len16_B | Len16_B |         16 |     27.30 ns |   0.487 ns |     0.560 ns |      - |      - |         - |
| Calculate_FormulaCalculator | Len16_C | Len16_C |         17 |     24.22 ns |   0.120 ns |     0.112 ns |      - |      - |         - |
| Calculate_FormulaCalculator | Len64_A | Len64_A |         64 |    151.69 ns |   2.277 ns |     2.130 ns |      - |      - |         - |
| Calculate_FormulaCalculator | Len64_B | Len64_B |         65 |    124.38 ns |   1.105 ns |     0.980 ns |      - |      - |         - |
| Calculate_FormulaCalculator | Len64_C | Len64_C |         67 |    136.80 ns |   1.291 ns |     1.078 ns |      - |      - |         - |
| Calculate_ClosedXml         | Len08_A | Len08_A |          8 |    826.67 ns |   3.604 ns |     3.372 ns | 0.2050 | 0.0010 |    1720 B |
| Calculate_ClosedXml         | Len08_B | Len08_B |          9 |    840.66 ns |   4.533 ns |     4.240 ns | 0.2050 |      - |    1720 B |
| Calculate_ClosedXml         | Len08_C | Len08_C |          9 |    856.34 ns |   6.427 ns |     6.012 ns | 0.2050 |      - |    1720 B |
| Calculate_ClosedXml         | Len16_A | Len16_A |         16 |  1,110.88 ns |   6.327 ns |     5.918 ns | 0.2403 |      - |    2016 B |
| Calculate_ClosedXml         | Len16_B | Len16_B |         16 |  1,109.43 ns |   4.859 ns |     4.307 ns | 0.2403 |      - |    2016 B |
| Calculate_ClosedXml         | Len16_C | Len16_C |         17 |  1,122.15 ns |   4.942 ns |     4.381 ns | 0.2403 |      - |    2016 B |
| Calculate_ClosedXml         | Len64_A | Len64_A |         64 |  3,915.19 ns |  17.746 ns |    14.819 ns | 0.5112 |      - |    4336 B |
| Calculate_ClosedXml         | Len64_B | Len64_B |         65 |  3,468.41 ns |  11.385 ns |    10.650 ns | 0.4883 |      - |    4096 B |
| Calculate_ClosedXml         | Len64_C | Len64_C |         67 |  3,715.43 ns |  24.687 ns |    19.274 ns | 0.4959 |      - |    4176 B |
| Calculate_DataTable         | Len08_A | Len08_A |          8 |    394.04 ns |   5.929 ns |     5.546 ns | 0.3133 | 0.0005 |    2624 B |
| Calculate_DataTable         | Len08_B | Len08_B |          9 |    411.53 ns |   4.916 ns |     4.598 ns | 0.3152 | 0.0005 |    2640 B |
| Calculate_DataTable         | Len08_C | Len08_C |          9 |    402.55 ns |   5.081 ns |     4.753 ns | 0.3152 |      - |    2640 B |
| Calculate_DataTable         | Len16_A | Len16_A |         16 |    571.80 ns |   4.841 ns |     4.528 ns | 0.3548 |      - |    2992 B |
| Calculate_DataTable         | Len16_B | Len16_B |         16 |    618.60 ns |   4.627 ns |     4.101 ns | 0.3586 |      - |    3000 B |
| Calculate_DataTable         | Len16_C | Len16_C |         17 |    640.88 ns |   4.720 ns |     4.184 ns | 0.3586 |      - |    3016 B |
| Calculate_DataTable         | Len64_A | Len64_A |         64 |  2,415.66 ns |   9.052 ns |     8.467 ns | 0.8011 | 0.0038 |    6704 B |
| Calculate_DataTable         | Len64_B | Len64_B |         65 |  2,335.24 ns |   9.672 ns |     9.047 ns | 0.7324 |      - |    6152 B |
| Calculate_DataTable         | Len64_C | Len64_C |         67 |  2,355.85 ns |  12.765 ns |    11.941 ns | 0.7553 | 0.0038 |    6344 B |
| Calculate_IronPython        | Len08_A | Len08_A |          8 | 10,044.13 ns |  92.625 ns |    86.642 ns | 5.0964 | 0.0153 |   42683 B |
| Calculate_IronPython        | Len08_B | Len08_B |          9 | 10,050.95 ns |  98.654 ns |    87.454 ns | 5.1117 | 0.3815 |   42836 B |
| Calculate_IronPython        | Len08_C | Len08_C |          9 | 10,027.13 ns |  78.041 ns |    73.000 ns | 5.1117 | 0.3967 |   42828 B |
| Calculate_IronPython        | Len16_A | Len16_A |         16 | 10,604.32 ns |  64.420 ns |    60.259 ns | 5.1270 | 0.3662 |   43108 B |
| Calculate_IronPython        | Len16_B | Len16_B |         16 |  9,936.09 ns |  84.497 ns |    79.038 ns | 5.0049 | 0.4272 |   42044 B |
| Calculate_IronPython        | Len16_C | Len16_C |         17 | 10,543.45 ns | 128.326 ns |   120.037 ns | 5.1270 | 0.3662 |   43284 B |
| Calculate_IronPython        | Len64_A | Len64_A |         64 | 18,362.03 ns | 187.671 ns |   175.547 ns | 6.8359 | 0.4883 |   57486 B |
| Calculate_IronPython        | Len64_B | Len64_B |         65 | 16,826.55 ns | 178.641 ns |   158.361 ns | 6.4697 | 0.4883 |   54845 B |
| Calculate_IronPython        | Len64_C | Len64_C |         67 | 17,044.73 ns | 187.408 ns |   175.302 ns | 6.5918 | 0.4883 |   55197 B |
| Calculate_NCalc             | Len08_A | Len08_A |          8 |    200.22 ns |   1.073 ns |     1.004 ns | 0.1223 | 0.0002 |    1024 B |
| Calculate_NCalc             | Len08_B | Len08_B |          9 |    191.64 ns |   1.015 ns |     0.949 ns | 0.1194 |      - |    1000 B |
| Calculate_NCalc             | Len08_C | Len08_C |          9 |    191.64 ns |   0.979 ns |     0.915 ns | 0.1194 |      - |    1000 B |
| Calculate_NCalc             | Len16_A | Len16_A |         16 |    264.01 ns |   0.652 ns |     0.545 ns | 0.1545 |      - |    1296 B |
| Calculate_NCalc             | Len16_B | Len16_B |         16 |    263.93 ns |   1.211 ns |     1.133 ns | 0.1516 |      - |    1272 B |
| Calculate_NCalc             | Len16_C | Len16_C |         17 |    250.79 ns |   1.373 ns |     1.217 ns | 0.1488 |      - |    1248 B |
| Calculate_NCalc             | Len64_A | Len64_A |         64 |  1,344.72 ns |   4.088 ns |     3.824 ns | 0.6371 | 0.0019 |    5344 B |
| Calculate_NCalc             | Len64_B | Len64_B |         65 |  1,046.57 ns |   2.342 ns |     2.076 ns | 0.5226 | 0.0019 |    4384 B |
| Calculate_NCalc             | Len64_C | Len64_C |         67 |  1,185.35 ns |   2.157 ns |     1.912 ns | 0.5589 | 0.0019 |    4680 B |
| Calculate_xFunc             | Len08_A | Len08_A |          8 |    339.94 ns |   0.602 ns |     0.534 ns | 0.0420 |      - |     352 B |
| Calculate_xFunc             | Len08_B | Len08_B |          9 |    340.50 ns |   0.505 ns |     0.447 ns | 0.0420 |      - |     352 B |
| Calculate_xFunc             | Len08_C | Len08_C |          9 |    340.92 ns |   0.649 ns |     0.607 ns | 0.0420 |      - |     352 B |
| Calculate_xFunc             | Len16_A | Len16_A |         16 |    565.96 ns |   2.062 ns |     1.929 ns | 0.0572 |      - |     480 B |
| Calculate_xFunc             | Len16_B | Len16_B |         16 |    565.26 ns |   1.106 ns |     1.034 ns | 0.0572 |      - |     480 B |
| Calculate_xFunc             | Len16_C | Len16_C |         17 |    560.01 ns |   1.003 ns |     0.889 ns | 0.0572 |      - |     480 B |
| Calculate_xFunc             | Len64_A | Len64_A |         64 |  2,962.74 ns |   9.635 ns |     9.012 ns | 0.2708 |      - |    2272 B |
| Calculate_xFunc             | Len64_B | Len64_B |         65 |  2,528.88 ns |   4.757 ns |     4.449 ns | 0.2251 | 0.0038 |    1888 B |
| Calculate_xFunc             | Len64_C | Len64_C |         67 |  2,673.37 ns |  29.144 ns |    25.835 ns | 0.2403 |      - |    2016 B |
| Calculate_ExprTk            | Len08_A | Len08_A |          8 | 30,043.81 ns | 188.572 ns |   157.466 ns |      - |      - |         - |
| Calculate_ExprTk            | Len08_B | Len08_B |          9 | 30,101.91 ns | 147.780 ns |   131.003 ns |      - |      - |         - |
| Calculate_ExprTk            | Len08_C | Len08_C |          9 | 30,060.54 ns |  64.289 ns |    60.136 ns |      - |      - |         - |
| Calculate_ExprTk            | Len16_A | Len16_A |         16 | 31,032.79 ns | 305.953 ns |   271.219 ns |      - |      - |         - |
| Calculate_ExprTk            | Len16_B | Len16_B |         16 | 31,077.05 ns |  80.948 ns |    75.719 ns |      - |      - |         - |
| Calculate_ExprTk            | Len16_C | Len16_C |         17 | 30,968.06 ns | 141.665 ns |   132.513 ns |      - |      - |         - |
| Calculate_ExprTk            | Len64_A | Len64_A |         64 | 41,191.32 ns | 177.281 ns |   165.828 ns |      - |      - |         - |
| Calculate_ExprTk            | Len64_B | Len64_B |         65 | 39,315.49 ns | 227.923 ns |   213.199 ns |      - |      - |         - |
| Calculate_ExprTk            | Len64_C | Len64_C |         67 | 41,497.64 ns | 751.869 ns | 1,054.015 ns |      - |      - |         - |
