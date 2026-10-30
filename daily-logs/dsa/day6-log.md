## [Day 6]

**Daily target:** 4/4 complete

### 🧩 Problems Solved
| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Course Schedule II | Kahn's algorithm and indegree-based topological sorting | ✅ | [`15_course_schedule_2.cpp`](../../dsa/15_course_schedule_2.cpp) |
| Partition Equal Subset Sum | 0/1 Knapsack; descending DP iteration prevents element reuse | ✅ | [`16_partition_equal_subset_sum.cpp`](../../dsa/16_partition_equal_subset_sum.cpp) |

### 🔄 Strict Revision Results
- **Number of Islands:** Passed.
- **Maximum Subarray:** Passed.

### 💡 Core Takeaways & Mistakes
- **Topological Sort:** Apply Kahn's algorithm using indegrees to construct a valid ordering.
- **0/1 Knapsack:** Descending DP iteration prevents reusing an element; bitset DP can use word-level parallelism.
- **Kadane's Algorithm:** Preserve the nonempty-subarray invariant.
- **Progress:** First-pass code accuracy improved; both new implementations were correct without requiring fixes.

### ⏭️ Carry Forward / Next
- **Strict revisions cleared:** 6 — House Robber, Rotting Oranges, Coin Change, Longest Substring, Number of Islands, Maximum Subarray.
- **Pending reattempts:** Two Sum, Best Time to Buy and Sell Stock, Contains Duplicate, Product of Array Except Self, Course Schedule, Unique Paths, Number of Provinces, Decode Ways.

> Historical record preserved from uploaded log. Backfill repairs links; new reference code is not the original submission. Dates and assessments are user-provided, not independently reverified.
