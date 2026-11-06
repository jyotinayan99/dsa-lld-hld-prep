## [Day 14]

**Daily target:** 6/6 complete

### 🧩 Problems Solved

| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Max Area of Island | Grid DFS/BFS; connected-component traversal and maximum island area tracking | ✅ | [`39_max_area_of_island.cpp`](../../dsa/39_max_area_of_island.cpp) |
| Longest Repeating Character Replacement | Sliding window; character-frequency tracking and replacement-budget invariant | ✅ | [`40_longest_repeating_character_replacement.cpp`](../../dsa/40_longest_repeating_character_replacement.cpp) |
| Kth Smallest Element in a BST | Inorder traversal; exploit BST ordering to locate the kth smallest element | ✅ | [`41_kth_smallest_element_in_a_bst.cpp`](../../dsa/41_kth_smallest_element_in_a_bst.cpp) |
| K Closest Points to Origin | Heap-based selection; maintain the k closest points using a bounded max-heap | ✅ | [`42_k_closest_points_to_origin.cpp`](../../dsa/42_k_closest_points_to_origin.cpp) |

### 🔄 Strict Revision Results

- **Partition Equal Subset Sum:** Passed.
- **Pacific Atlantic Water Flow:** Passed.
- **Partition Equal Subset Sum approach:** Independently reconstructed the 0/1 Knapsack DP formulation; used descending iteration to prevent reusing elements while checking whether a subset reaches half the total sum.
- **Pacific Atlantic Water Flow approach:** Reproduced reverse multi-source graph traversal from both ocean boundaries; identified cells reachable from both oceans through the intersection of traversal results.
- **Progress:** Cleared two previously studied problems through independent implementation, reinforcing dynamic programming and graph traversal patterns.

### 💡 Core Takeaways & Mistakes

- **Max Area of Island:** Applied DFS/BFS to traverse connected land cells in a grid; tracked visited cells and accumulated component sizes to determine the maximum island area.
- **Longest Repeating Character Replacement:** Used a variable-size sliding window with character-frequency tracking; maintained the replacement-budget condition `window_length - max_frequency <= k` to identify the longest valid window.
- **Kth Smallest Element in a BST:** Leveraged the sorted order produced by inorder traversal of a BST; counted visited nodes to locate the kth smallest element without sorting all values.
- **K Closest Points to Origin:** Applied heap-based selection using squared Euclidean distances to avoid unnecessary square-root calculations; maintained a max-heap of size $k$ for $O(n \log k)$ time.
- **Partition Equal Subset Sum:** Reinforced the subset-sum transformation and the importance of descending DP updates in 0/1 Knapsack problems.
- **Pacific Atlantic Water Flow:** Strengthened reverse graph traversal reasoning; starting from destination boundaries avoids redundant searches from every cell.
- **Progress:** Completed four new problems and two strict revisions, maintaining the 6/6 daily target. Graph traversal and heap mechanics increasingly translated into independent implementations with minimal assistance.

### ⏭️ Carry Forward / Next

- **Overall DSA tracker:** 43 unique problems solved.
- **Strict revisions cleared:** 19.
- **Pending strict revisions:** 24.
- **Next focus:** Continue the six-problem format with four new problems and two strict revisions.
- **Pattern focus:** Include at least one dynamic programming problem and one graph problem while strengthening sliding windows, tree traversal, and heap-based selection.
- **Revision focus:** Maintain independent reconstruction of previously studied algorithms and improve consistency across unfamiliar problem patterns.

> Historical record preserved from user-provided log. Code references follow the assumed sequential repository naming convention and should be verified against actual filenames. Dates and assessments are user-provided, not independently reverified.