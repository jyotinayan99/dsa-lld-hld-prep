## [Day 7]

**Daily target:** 4/4 complete

### 🧩 Problems Solved
| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Pacific Atlantic Water Flow | Reverse multi-source BFS from both ocean borders inward | ✅ | [`17_pacific_atlantic_water_flow.cpp`](../../dsa/17_pacific_atlantic_water_flow.cpp) |
| Longest Increasing Subsequence | Bottom-up DP ($O(n^2)$); reviewed tails optimization ($O(n \log n)$) | ✅ | [`18_longest_increasing_subsequence.cpp`](../../dsa/18_longest_increasing_subsequence.cpp) |

### 🔄 Strict Revision Results
- **Product of Array Except Self:** Passed.
- **Course Schedule:** Passed.
- **Course Schedule note:** Initially drafted the LC 210 function layout instead of LC 207, then identified and corrected it immediately.

### 💡 Core Takeaways & Mistakes
- **Pacific Atlantic Water Flow:** Independently implemented reverse multi-source BFS from each ocean's borders.
- **Longest Increasing Subsequence:** Derived the $O(n^2)$ bottom-up recurrence and reviewed the $O(n \log n)$ binary-search tails optimization.
- **Course Schedule:** Applied Kahn's topological sort and explained cycle detection through indegree tracking.

### ⏭️ Carry Forward / Next
- **Strict revisions cleared:** 8 — House Robber, Rotting Oranges, Coin Change, Longest Substring, Number of Islands, Maximum Subarray, Product of Array Except Self, Course Schedule.
- **Pending reattempts:** Two Sum, Best Time to Buy and Sell Stock, Contains Duplicate, Unique Paths, Number of Provinces, Decode Ways.

> Historical record preserved from uploaded log. Backfill repairs links; new reference code is not the original submission. Dates and assessments are user-provided, not independently reverified.
