ShortestPathWithStrings
=======================

Find the shortest path using strings

[![Build Status](https://travis-ci.org/Mithrilhall/ShortestPathWithStrings.svg?branch=master)](https://travis-ci.org/Mithrilhall/ShortestPathWithStrings)

## What It Does

`ShortestPathWithStrings` is a .NET Framework 4.5 C# console application that finds paths between two nodes in a hardcoded 19-node weighted undirected graph (`A`–`S`, pictured in [ShortestPath.png](ShortestPath.png)) using string-encoded adjacency lists and edge weights instead of graph/node classes.

When run, the application:
1. Prompts for a **source** node and a **destination** node (single letters `A`–`S`, case-insensitive, surrounding whitespace trimmed).
2. Validates both inputs and exits with `Invalid source node.` or `Invalid destination node.` if either is not in `A`–`S`.
3. Recursively enumerates all simple (cycle-free) paths from source to destination and calculates each path's total edge weight.
4. Prints:
   - Every path found and its total weight
   - **Shortest Physical Path**: the path with the fewest nodes
   - **Shortest value Path**: the path with the lowest total edge weight
   - **Total paths**: the number of simple paths found
5. Waits for `Enter` before exiting.

### Example Output

```text
Enter source: O

Enter destination: S

OPS - 190
OQRS - 135
OQS - 140
OS - 300

Shortest Physical Path: OS (300)
Shortest value Path: OQRS (135)

Total paths: 4
```

## Build and Run

### Windows (Visual Studio / MSBuild)

Open `ShortestPathWithStrings.sln` in Visual Studio and build/run, or use MSBuild from a Developer Command Prompt:

```bat
msbuild ShortestPathWithStrings.sln /p:Configuration=Debug
ShortestPathWithStrings\bin\Debug\ShortestPathWithStrings.exe
```

### Linux / macOS (Mono)

Build the solution with `xbuild` and run with `mono`:

```bash
xbuild ShortestPathWithStrings.sln
mono ShortestPathWithStrings/bin/Debug/ShortestPathWithStrings.exe
```

Or compile directly with `mcs`:

```bash
mcs -out:ShortestPathWithStrings.exe ShortestPathWithStrings/Program.cs ShortestPathWithStrings/Properties/AssemblyInfo.cs
mono ShortestPathWithStrings.exe
```
