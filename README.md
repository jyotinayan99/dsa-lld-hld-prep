# Backend interview preparation

C++ DSA practice, low-level design, high-level design, and daily learning logs.

## Start here
- [Progress ledger](PROGRESS.md): named problems and revision status.
- [Backfill audit](BACKFILL_AUDIT.md): sources, limits, and missing history.
- [Additional visible-chat notes](notes/visible-chat-notes.md).
- [Daily log template](daily-logs/dsa/TEMPLATE.md).

## Daily logs
- [Day 1](daily-logs/dsa/day1-log.md)
- [Day 2](daily-logs/dsa/day2-log.md)
- [Day 3](daily-logs/dsa/day3-log.md)
- [Day 4](daily-logs/dsa/day4-log.md)
- [Day 5](daily-logs/dsa/day5-log.md)
- [Day 6](daily-logs/dsa/day6-log.md)
- [Day 7](daily-logs/dsa/day7-log.md)

## Structure
- `dsa/`: one standalone C++17 program per problem. File numbers are repository identifiers, not LeetCode IDs or session order.
- `lld/` and `hld/`: reserved for future work; no completed design sessions reconstructed.
- `daily-logs/`: historical session notes and future templates.

## Compile and run
Requires a C++17 compiler. Each source has its own main; compile one at a time.

Windows PowerShell, from the repository root:
```powershell
New-Item -ItemType Directory -Force build
 g++ -std=c++17 -Wall -Wextra dsa/6_house_robber.cpp -o build/house_robber.exe
 .\build\house_robber.exe
```
The first six files print examples. Added reference files run assertions; do not compile with NDEBUG when checking them. Inputs follow standard interview problem constraints; recursive DFS can exhaust the stack on very deep graphs/grids.

## Apply this package to your existing checkout
Extract elsewhere first, then copy the contents into the existing repository. Retain your local `.git` directory. The archive excludes `.git` metadata. Delete the old `day1-log.txt` through `day7-log.txt` after replacing them with the `.md` versions.

Review and commit locally:
```powershell
git status
git diff
git add README.md PROGRESS.md BACKFILL_AUDIT.md .gitignore dsa daily-logs notes lld hld
git commit -m "Backfill documented DSA preparation and repair practice harnesses"
```
If starting in a new folder, run `git init` first. No commits or pushes were performed for this backfill.

## Evidence policy
Uploaded code and logs are distinguished from assistant reference code. Solved, reviewed, and strict revision cleared are separate states. The full source chat was unavailable; unknown history remains explicit in the audit.
