## [Day 8]

**Daily target:** 3/3 complete

### 🧩 Problems Solved
| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Search in Rotated Sorted Array | Modified binary search over the sorted half | ✅ | [`19_search_rotated_sorted.cpp`](../../dsa/19_search_rotated_sorted.cpp) |
| Binary Tree Level Order Traversal | Tree BFS with queue-level tracking | ✅ | [`20_binary_tree_level_order.cpp`](../../dsa/20_binary_tree_level_order.cpp) |
| Top K Frequent Elements | Hash map and min-heap ($O(N \log k)$) | ✅ | [`21_top_k_frequent.cpp`](../../dsa/21_top_k_frequent.cpp) |

### 💡 Core Takeaways & Mistakes
- **Search in Rotated Sorted Array:** Identify the sorted half and use the correct boundary comparisons.
- **Level Order Traversal:** Track `level_size` to group queued nodes into rows.
- **Top K Frequent Elements:** Use a custom comparator with a min-priority queue to maintain the most frequent elements.

### ⏭️ Carry Forward / Next
- **Strict revisions cleared:** 8 — House Robber, Rotting Oranges, Coin Change, Longest Substring, Number of Islands, Maximum Subarray, Product of Array Except Self, Course Schedule.
- **Pending reattempts:** Two Sum, Best Time to Buy and Sell Stock, Contains Duplicate, Unique Paths, Number of Provinces, Decode Ways.

> Historical record preserved from uploaded log. Backfill repairs links; new reference code is not the original submission. Dates and assessments are user-provided, not independently reverified.
