## [Day 2] - 2026-10-19

### 🧩 Problems Solved
| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Product of Array Except Self | Prefix/Suffix products ($O(N)$ time, $O(1)$ extra space) | ✅ | [`7_product_except_self.cpp`](../../dsa/7_product_except_self.cpp) |
| Maximum Subarray | Kadane's Algorithm (local max ending at index) | ✅ | [`4_maximum_subarray.cpp`](../../dsa/4_maximum_subarray.cpp) |
| Number of Islands | Grid DFS / Connected Components with visited marking | ✅ | [`5_no_of_islands.cpp`](../../dsa/5_no_of_islands.cpp) |
| House Robber | 1D DP with rolling states ($O(1)$ space optimization) | ✅ | [`6_house_robber.cpp`](../../dsa/6_house_robber.cpp) |

### 💡 Core Takeaways & Mistakes
- **Kadane's Gotcha:** Correctly compare with `nums[i]` rather than resetting sub-problem sums to 0 prematurely.
- **Graph Traversal:** Always mark nodes as visited *before* recursively exploring neighbors to prevent infinite loops.
- **DP Bound Check:** Account for single-element/boundary edge cases during initialization.

### ⏭️ Revision Queue & Next
- **Revision:** Reattempt all 4 problems without hints before next sprint session.
- **Day 3 Focus:** Continue DSA sprint progression.

> Historical record preserved from uploaded log. Backfill repairs links; new reference code is not the original submission. Dates and assessments are user-provided, not independently reverified.
