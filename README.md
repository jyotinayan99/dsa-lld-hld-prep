# Backend Interview Preparation

A working notebook for backend and software-design interview practice: algorithm solutions, small object-oriented design exercises, architecture notes, and the learning logs behind them. The examples are for study and discussion; they are not production-ready libraries.

## What is here

- **Algorithms and data structures** — 58 standalone C++ solutions covering arrays and hash maps, sliding windows, graphs, dynamic programming, trees and linked lists, intervals, heaps, binary search, and backtracking. Each file is a separate program; numeric prefixes are repository labels, not problem-platform IDs. Start in [`dsa/`](dsa/).
- **Low-level design** — eight small C# console projects, each centered on a familiar design problem:
  - [`ElevatorSystem`](lld/ElevatorSystem/) — hall and cabin requests, elevator selection, and step-based movement.
  - [`LRUCache`](lld/LRUCache/) — constant-time lookup and eviction using a dictionary and linked list.
  - [`LoggingSystem`](lld/LoggingSystem/) — log-level handlers with console and file appenders.
  - [`ParkingLot`](lld/ParkingLot/) — spot compatibility, parking tickets, pricing strategies, and tests.
  - [`PubSub`](lld/PubSub/) — in-memory topics and synchronous subscriber delivery.
  - [`SplitWise`](lld/SplitWise/) — expense splits and netted balances between group members.
  - [`TicTacToe`](lld/TicTacToe/) — board validation, turns, wins, and draws.
  - [`VendingMachine`](lld/VendingMachine/) — inventory and transaction flows modeled as states.
- **High-level design** — three lecture notes on network protocols, the CAP theorem, and monoliths versus microservices in [`hld/`](hld/).
- **Learning logs** — [20 DSA study-day entries](daily-logs/dsa/) and a reusable [log template](daily-logs/dsa/TEMPLATE.md).

## How to explore

The DSA files include their own `main` functions, so compile one solution at a time with a C++17 compiler. Each LLD folder contains a runnable C# example; the repository currently has projects targeting both .NET 9 and .NET 10. The DSA logs are personal study notes, while the HLD documents are reference material.

The most useful way to read this repository is to compare the implementation with the problem or design idea it demonstrates. Some examples include tests; others are compact exercises whose behavior is shown by their console program. In folders that also contain a `Combined.txt` snapshot, the individual project source files are the maintained versions.
