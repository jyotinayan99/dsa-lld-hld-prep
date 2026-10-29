## [Day 3] - 2026-10-20

### 🔄 Revision Checkpoint (3/3)
- **Verified:** Maximum Subarray (all-negative), Number of Islands (DFS visited order), House Robber (single element).

### 🧩 Problems Solved
| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Rotting Oranges | Multi-source BFS tracking levels ($O(mn)$) | ✅ | [`8_rotting_oranges.cpp`](../../dsa/8_rotting_oranges.cpp) |
| Coin Change | Unbounded 1D DP with safe sentinels ($O(\text{amount} \times n)$) | ✅ | [`9_coin_change.cpp`](../../dsa/9_coin_change.cpp) |
| Longest Substring Without Repeating | Sliding Window with last-seen index jumps ($O(n)$) | ✅ | [`10_longest_substring.cpp`](../../dsa/10_longest_substring.cpp) |

### 💡 Core Takeaways & Mistakes
- **Multi-source BFS:** Push all initial sources into the queue simultaneously to measure time through uniform levels.
- **Sliding Window:** Window boundaries must move monotonically forward; use last-seen index mapping to jump left pointers safely.
- **Gotchas:** Watch out for inverted queue checks (`while(!q.empty())`) and syntax slips in ternary return statements.

### ⏭️ Revision Queue & Next
- **Pending Reattempts:** Day 1 block & Day 2 block (no-hint execution required).
- **Day 4 Focus:** Continue DSA sprint progression.

> Historical record preserved from uploaded log. Backfill repairs links; new reference code is not the original submission. Dates and assessments are user-provided, not independently reverified.
