#include <iostream>

using namespace std;

struct ListNode {
    int val;
    ListNode *next;
    ListNode(int x) : val(x), next(nullptr) {}
};

class Solution {
public:
    bool hasCycle(ListNode* head) {
        ListNode* slow = head;
        ListNode* fast = head;

        while (fast != nullptr && fast->next != nullptr) {
            slow = slow->next;
            fast = (fast->next)->next;

            if (slow == fast)
                return true;
        }

        return false;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Create a linked list with a cycle: 3 -> 2 -> 0 -> -4 (points back to 2)
    ListNode* head = new ListNode(3);
    head->next = new ListNode(2);
    head->next->next = new ListNode(0);
    head->next->next->next = new ListNode(-4);
    head->next->next->next->next = head->next; // Creates cycle

    Solution sol;
    bool result = sol.hasCycle(head);

    cout << "Has Cycle: " << (result ? "true" : "false") << "\n";

    return 0;
}