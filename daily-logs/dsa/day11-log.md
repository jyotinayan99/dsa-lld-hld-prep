## [Day 11]

**Daily target:** 6/6 complete

### 🧩 Problems Solved

| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Minimum Path Sum | Grid DP; space-optimized recurrence with correct update ordering | ✅ | [`27_minimum_path_sum.cpp`](../../dsa/27_minimum_path_sum.cpp) |
| Validate Binary Search Tree | Recursive DFS with ancestor-imposed lower and upper bounds | ✅ | [`28_validate_binary_search_tree.cpp`](../../dsa/28_validate_binary_search_tree.cpp) |
| 3Sum | Sorting and two pointers; duplicate skipping and $O(n^2)$ search | ✅ | [`29_3sum.cpp`](../../dsa/29_3sum.cpp) |
| Find Minimum in Rotated Sorted Array | Modified binary search; candidate-preserving boundaries and $O(\log n)$ convergence | ✅ | [`30_find_minimum_in_rotated_sorted_array.cpp`](../../dsa/30_find_minimum_in_rotated_sorted_array.cpp) |

### 🔄 Strict Revision Results

- **Contains Duplicate:** Passed.
- **Unique Paths:** Passed.
- **Contains Duplicate approach:** Independently reproduced the optimal hash-set solution for detecting duplicates in expected $O(n)$ time.
- **Unique Paths approach:** Reproduced the space-optimized grid DP solution using a one-dimensional state array.
- **Progress:** Cleared two pending strict revisions while increasing the daily workload from four to six problems.

### 💡 Core Takeaways & Mistakes

- **Minimum Path Sum:** Applied bottom-up grid DP with $O(n)$ auxiliary space; maintained correct update ordering so each state uses the current row's left value and previous row's upper value.
- **Validate Binary Search Tree:** Used recursive DFS with inherited ancestor bounds rather than checking only immediate parent-child relationships; handled boundary values safely using wider integer bounds.
- **3Sum:** Combined sorting with a two-pointer search to achieve $O(n^2)$ time; skipped duplicates to avoid repeated triplets.
- **Rotated Array Binary Search:** Compared the midpoint with the right boundary to identify the half containing the minimum; preserved valid candidates while shrinking the search interval.
- **DP Connection:** Minimum Path Sum and Unique Paths share the same grid traversal structure but use different transitions: one minimizes accumulated cost, while the other counts valid paths.
- **Progress:** Completed four new problems and two strict revisions, successfully transitioning to the 6-problem daily format while maintaining independent implementations.

### ⏭️ Carry Forward / Next

- **Overall DSA tracker:** 31 unique problems solved.
- **Strict revisions cleared:** 13.
- **Pending strict revisions:** 18.
- **Next focus:** Maintain the six-problem format with four new problems and two strict revisions.
- **Pattern focus:** Continue strengthening dynamic programming, structural data structures, binary search invariants, and two-pointer techniques.
- **Revision focus:** Reproduce previously solved problems independently under strict revision conditions.