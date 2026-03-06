# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Run

```bash
# Build the project
dotnet build

# Run the main program
dotnet run

# Build and run in one command
dotnet run --project examples-capitalone.csproj
```

## Project Overview

This is a C# algorithm examples collection targeting .NET 10.0. The codebase implements various algorithmic patterns and data structures commonly used in coding interviews and competitive programming. The project is organized as a console application where examples can be enabled/disabled by commenting/uncommenting code in `Program.cs`.

## Architecture

### File Organization by Algorithm Category

The codebase is organized into static classes, each focused on a specific algorithmic pattern:

- **EStrings.cs** - String manipulation algorithms (median finder, longest common prefix with Trie, anagram counting, semi-palindromes with dynamic programming)
- **EArray.cs** - Basic array operations (reverse, rotate, merge sorted arrays, running sum)
- **EHashmap.cs** - Hash-based algorithms (longest consecutive sequence, four sum, group anagrams, happy numbers)
- **ESlidingWindow.cs** - Sliding window patterns (max profit trading, min window substring, find substring with word concatenation)
- **EMatrix.cs** - Matrix operations (rotation, spiral traversal, island counting with BFS, enclaves)
- **EPointers.cs** - Two-pointer techniques (trapping rain water, move zeros, remove duplicates, two sum II)
- **EGreedy.cs** - Greedy algorithms (interval scheduling, gas station circuit, jump game II)
- **ERecursion.cs** - Recursive and binary search algorithms (sort array, binary search, search in rotated sorted array)
- **BinarySearch.cs** - Empty placeholder file

### Key Implementation Patterns

**Naming Convention**: All example classes use the prefix `E` (e.g., `EStrings`, `EArray`) to indicate they are example implementations.

**Algorithm Organization**: Each class groups related algorithms using `#region` directives. For example, `EStrings.cs` contains regions for `findMedianFromDataStream`, `longCommonPrefix`, `countAnagrams`, and `semiPalindromes`.

**Comments and Documentation**: Code includes Spanish language comments explaining algorithm logic. Some complex algorithms (like semi-palindromes) have dedicated markdown documentation (see `semiPalindromo.md`).

**Main Entry Point**: `Program.cs` serves as a testing ground where examples are instantiated and called. To test different algorithms, comment/uncomment the relevant lines in `Program.cs`.

### Notable Algorithms

**MedianFinder** (`EStrings.cs:5-42`): Uses two heaps (max-heap for lower half, min-heap for upper half) to efficiently find the median of a data stream.

**Trie Implementation** (`EStrings.cs:50-115`): Implements a Trie for finding the longest common prefix across multiple strings.

**Semi-Palindromes** (`EStrings.cs:202-297`): Complex dynamic programming solution that pre-calculates costs using divisor-based symmetry checking, then uses DP for optimal partitioning.

**Matrix BFS Patterns** (`EMatrix.cs:80-189`): Implements breadth-first search for island counting and enclave problems using directional arrays and queues.

## Testing

The project uses manual testing through `Program.cs`. To test an algorithm:
1. Uncomment the relevant test code in `Program.cs`
2. Run `dotnet run`
3. Check console output

There are no automated unit tests in this project.

## Language and Style

- Code comments are in Spanish
- Variable names are in Spanish (e.g., `cantidadDeNumeros`, `punteroIzquierdo`)
- Algorithm names remain in English (e.g., `binarySearch`, `twoSumII`)
- Uses modern C# features: pattern matching, tuples, collection expressions
