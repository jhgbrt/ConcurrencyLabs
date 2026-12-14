ConcurrencyLabs
===============

Small exercises on concurrency and memory behaviour in .NET. Each lab is a unit test that
**fails on purpose**. Find out why it fails, then change the code so that it passes.

Requirements: .NET 11 SDK.

```
dotnet test
```

The project always builds with JIT optimizations on (`<Optimize>true</Optimize>`), also in
Debug, because some bugs only show up in optimized code. Tests run one at a time, so the labs
do not influence each other.

| Lab | Topic | Notes |
|-----|-------|-------|
| 01 | Non-atomic increment (`counter++`) from two threads | |
| 02 | Torn reads of a value larger than a machine word | Uses a 16-byte struct, so it fails on x64. On a 32-bit process a plain `long` tears the same way. |
| 03 | Lazy initialization without memory barriers | Skipped on x86/x64: these CPUs never reorder two loads, and the current JIT does not cache the field, so the bug cannot be observed there. It can still show on ARM64. The code is wrong on every platform. |
| 04 | A stop flag that the JIT hoists out of the loop | Needs optimized code (see above). |
| 05 | Cache-friendly traversal of a 2D array | The first run writes a `benchmark` file to the output folder and fails. Later runs pass when the code is at least 3 times faster. Record the benchmark with the original code; delete `bin/*/net11.0/benchmark` to record it again. |

Site: https://jhgbrt.github.io/ConcurrencyLabs/
