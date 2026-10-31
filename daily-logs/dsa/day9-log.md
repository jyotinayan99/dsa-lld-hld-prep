## [Day 9]

**Daily target:** 4/4 complete

### 🧩 Problems Solved

| Problem | Pattern / Insight | Status | Code Ref |
| :--- | :--- | :---: | :--- |
| Reverse Linked List | Iterative three-pointer reversal; safely redirect `next` pointers | ✅ | [`21_reverse_linked_list.cpp`](../../dsa/21_reverse_linked_list.cpp) |
| Linked List Cycle | Floyd's slow and fast pointers; detect cycles using relative-speed reasoning | ✅ | [`22_linked_list_cycle.cpp`](../../dsa/22_linked_list_cycle.cpp) |
| Daily Temperatures | Monotonic stack; next greater element and strict comparison handling | ✅ | [`23_daily_temperatures.cpp`](../../dsa/23_daily_temperatures.cpp) |

### 🔄 Strict Revision Results

- **Two Sum:** Passed.
- **Approach:** Reproduced the optimal hash-map solution without requiring a reattempt.
- **Progress:** Cleared a pending Day 1 problem through strict revision.

### 💡 Core Takeaways & Mistakes

- **Linked List Reversal:** Applied three-pointer manipulation (`prev`, `curr`, `next`) to reverse a singly linked list in $O(n)$ time and $O(1)$ auxiliary space.
- **Floyd's Cycle Detection:** Used slow and fast pointers with safe null checks; understood why different traversal speeds guarantee a meeting point when a cycle exists.
- **Monotonic Stack:** Implemented Daily Temperatures using both traversal directions; understood how `<` versus `<=` affects stack invariants and equal-temperature handling.
- **Hash Maps:** Reproduced the optimal Two Sum solution using complement lookup in $O(n)$ expected time.
- **Progress:** All three new problems were solved correctly on the first implementation attempt, and the strict revision was cleared.

### ⏭️ Carry Forward / Next

- **Overall DSA tracker:** 24 unique problems solved.
- **Strict revisions cleared:** 10.
- **Pending strict revisions:** 14.
- **Next focus:** Continue clearing pending strict revisions while maintaining first-attempt accuracy on new problems.