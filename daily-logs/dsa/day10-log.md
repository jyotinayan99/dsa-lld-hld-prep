## [Day 10]

**Daily target:** 4/4 complete

### 🧩 Problems Solved

| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Remove Nth Node From End of List | Two-pointer gap technique; dummy node simplifies head deletion and edge cases | ✅ | [`24_remove_nth_node_from_end.cpp`](../../dsa/24_remove_nth_node_from_end.cpp) |
| Valid Parentheses | Stack-based bracket matching; correct nesting and safe stack access | ✅ | [`25_valid_parentheses.cpp`](../../dsa/25_valid_parentheses.cpp) |
| Merge Intervals | Sorting and greedy merging; handle overlapping and contained intervals | ✅ | [`26_merge_intervals.cpp`](../../dsa/26_merge_intervals.cpp) |

### 🔄 Strict Revision Results

- **Best Time to Buy and Sell Stock:** Passed.
- **Approach:** Independently reproduced the optimal single-pass solution by tracking the minimum price seen so far and maximizing profit.
- **Progress:** Cleared another pending Day 1 problem through strict revision.

### 💡 Core Takeaways & Mistakes

- **Linked Lists:** Applied the two-pointer gap technique to locate the node preceding the deletion target; used a dummy node to handle head deletion uniformly and considered memory ownership in C++.
- **Stacks:** Used a stack to validate bracket matching and nesting; ensured safe access by checking whether the stack was empty before inspecting its top.
- **Merge Intervals:** Sorted intervals by starting position and greedily merged overlaps; handled fully contained intervals without incorrectly shrinking the merged range.
- **C++ Comparator Contract:** Reinforced that `std::sort` requires a strict weak ordering; comparators must not return `true` for equal elements.
- **Stock Profit:** Reproduced the optimal $O(n)$ time, $O(1)$ space solution using a running minimum price.
- **Progress:** Completed all three new problems and cleared one strict revision, maintaining the 4/4 daily target.

### ⏭️ Carry Forward / Next

- **Overall DSA tracker:** 27 unique problems solved.
- **Strict revisions cleared:** 11.
- **Pending strict revisions:** 16.
- **Next focus:** Continue introducing new DSA patterns while revisiting previously solved problems under strict revision conditions.
- **C++ focus:** Preserve correct comparator semantics, pointer safety, and edge-case handling in future implementations.

> Historical record preserved from user-provided log. Code references follow the assumed sequential repository naming convention and should be verified against actual filenames. Dates and assessments are user-provided, not independently reverified.