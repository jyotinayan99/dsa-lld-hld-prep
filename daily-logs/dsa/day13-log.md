## [Day 13]

**Daily target:** 6/6 complete

### 🧩 Problems Solved

| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Longest Common Subsequence | 2D DP; matching-character recurrence and optimal subsequence construction | ✅ | [`35_longest_common_subsequence.cpp`](../../dsa/35_longest_common_subsequence.cpp) |
| Implement Trie (Prefix Tree) | Trie data structure; shared prefix storage, character traversal, and exact-word termination | ✅ | [`36_implement_trie.cpp`](../../dsa/36_implement_trie.cpp) |
| Group Anagrams | Hashing with character-frequency signatures; collision-free grouping of anagrams | ✅ | [`37_group_anagrams.cpp`](../../dsa/37_group_anagrams.cpp) |
| Insert Interval | Greedy interval merging; linear scan through three ordered regions | ✅ | [`38_insert_interval.cpp`](../../dsa/38_insert_interval.cpp) |

### 🔄 Strict Revision Results

- **Search in Rotated Sorted Array:** Passed.
- **Longest Increasing Subsequence:** Passed.
- **Search in Rotated Sorted Array approach:** Independently reproduced modified binary search by identifying the sorted half and determining whether the target lies within its boundaries; achieved $O(\log n)$ time.
- **Longest Increasing Subsequence approach:** Reconstructed the $O(n^2)$ bottom-up DP recurrence independently, using previous elements to determine the longest increasing subsequence ending at each index.
- **Progress:** Cleared two pending strict revisions without algorithmic hints during implementation.

### 💡 Core Takeaways & Mistakes

- **Longest Common Subsequence:** Applied two-dimensional DP with the recurrence `dp[i][j] = 1 + dp[i-1][j-1]` when characters match; otherwise took the maximum of excluding either character. Understood why matching characters can be included in an optimal subsequence.
- **Implement Trie:** Built a prefix tree using shared character paths; distinguished complete-word searches from prefix searches using explicit end-of-word markers.
- **Group Anagrams:** Constructed fixed-size character-frequency signatures as hash-map keys; avoided ambiguity from string concatenation and grouped equivalent anagrams efficiently.
- **Insert Interval:** Developed an $O(n)$ greedy algorithm using three ordered regions: intervals before the insertion, overlapping intervals requiring merging, and intervals after the insertion.
- **Rotated Binary Search:** Reinforced the invariant that at least one half of a rotated sorted array is sorted; used boundary comparisons to discard the impossible half safely.
- **Longest Increasing Subsequence:** Revisited the $O(n^2)$ DP formulation and independently reconstructed the transition for extending increasing subsequences.
- **Progress:** Completed four new problems and two strict revisions, maintaining the 6/6 daily target with no algorithmic hints during strict revision implementations.

### ⏭️ Carry Forward / Next

- **Overall DSA tracker:** 39 unique problems solved.
- **Strict revisions cleared:** 17.
- **Pending strict revisions:** 22.
- **Next focus:** Continue the six-problem format with four new problems and two strict revisions.
- **Pattern focus:** Strengthen dynamic programming, trie operations, hashing strategies, modified binary search, and greedy interval processing.
- **Revision focus:** Maintain independent implementation standards while reinforcing algorithmic invariants, complexity analysis, and edge-case correctness.