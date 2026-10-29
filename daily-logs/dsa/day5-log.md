## [Day 5] - 2026-10-22

### 🔄 Strict Revision Results (Cleared: 2)
- **Coin Change:** Passed clean no-hint reattempt.
- **Longest Substring Without Repeating Characters:** Passed clean no-hint reattempt (nondecreasing left-boundary invariant maintained).

### 🧩 Problems Solved
| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Number of Provinces | Graph Connected Components via DFS (Recursive/Iterative) | ✅ | [`13_number_of_provinces.cpp`](../../dsa/13_number_of_provinces.cpp) |
| Decode Ways | 1D DP with valid single/double digit state transitions | ✅ | [`14_decode_ways.cpp`](../../dsa/14_decode_ways.cpp) |

### 💡 Core Takeaways & Insights
- **Connected Components:** Iterate through all nodes, launching a traversal (DFS/BFS) only on unvisited nodes to count independent components.
- **String DP (Decode Ways):** Carefully handle boundary states for valid numbers (1-26) and check for invalid leading zeros that block decodings.
- **Sliding Window:** Maintaining the nondecreasing left-boundary invariant ensures $O(N)$ time complexity without redundant pointer retreats.

### ⏭️ Revision Queue & Next
- **Cleared So Far:** House Robber, Rotting Oranges, Coin Change, Longest Substring.
- **Pending Reattempts:** Two Sum, Best Time to Buy/Sell, Contains Duplicate, Product Except Self, Maximum Subarray, Number of Islands, Course Schedule, Unique Paths, Number of Provinces, Decode Ways.
- **Day 6 Focus:** Continue DSA sprint progression and target next batch of revisions.

> Historical record preserved from uploaded log. Backfill repairs links; new reference code is not the original submission. Dates and assessments are user-provided, not independently reverified.
