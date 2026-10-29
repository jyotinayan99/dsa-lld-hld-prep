## [Day 4] - 2026-10-21

### 🔄 Strict Revision Results (Cleared: 2)
- **House Robber:** Clean no-hint reattempt passed.
- **Rotting Oranges:** Clean no-hint reattempt passed.

### 🧩 Problems Solved
| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Course Schedule | Directed DFS cycle detection using 3 states ($O(V+E)$) | ✅ | [`11_course_schedule.cpp`](../../dsa/11_course_schedule.cpp) |
| Unique Paths | Grid DP with 1D space optimization ($O(mn)$ time, $O(n)$ space) | ✅ | [`12_unique_paths.cpp`](../../dsa/12_unique_paths.cpp) |

### 💡 Core Takeaways & Mistakes
- **Cycle Detection:** Use a three-state tracking array (unvisited, visiting/active, visited) for directed graph DFS to correctly flag back-edges.
- **Space Optimization:** Compress 2D grid DP to 1D when transitions depend only on current and previous row elements.
- **Gotchas:** Watch out for parameter mismatches in recursive calls and incorrect base case initializations (`dp[0][0] = 1`).

### ⏭️ Revision Queue & Next
- **Pending Reattempts:** Two Sum, Best Time to Buy/Sell, Contains Duplicate, Product Except Self, Maximum Subarray, Number of Islands, Coin Change, Longest Substring, Course Schedule, Unique Paths.
- **Day 5 Focus:** Graph + DP with targeted revision of pending items.

> Historical record preserved from uploaded log. Backfill repairs links; new reference code is not the original submission. Dates and assessments are user-provided, not independently reverified.
