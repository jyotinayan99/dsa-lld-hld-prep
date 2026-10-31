
#include <iostream>
using namespace std;

struct ListNode {
    int val;
    ListNode *next;
    ListNode() : val(0), next(nullptr) {}
    ListNode(int x) : val(x), next(nullptr) {}
    ListNode(int x, ListNode *next) : val(x), next(next) {}
};

class Solution {
public:
    ListNode* removeNthFromEnd(ListNode* head, int n) {
        ListNode *dummy = new ListNode();
        dummy->next = head;

        ListNode *slow = dummy;
        ListNode *fast = dummy;

        for (int i=0; i<=n; i++) fast = fast->next;

        while (fast != nullptr) {
            slow = slow->next;
            fast = fast->next;
        }

        ListNode *t = slow->next;
        slow->next = (slow->next)->next;
        head = dummy->next;

        delete dummy;
        delete t;

        return head;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Create linked list: 1 -> 2 -> 3 -> 4 -> 5
    ListNode* head = new ListNode(1);
    head->next = new ListNode(2);
    head->next->next = new ListNode(3);
    head->next->next->next = new ListNode(4);
    head->next->next->next->next = new ListNode(5);

    int n = 2;

    Solution sol;
    head = sol.removeNthFromEnd(head, n);

    cout << "List after removal: ";
    ListNode* temp = head;

    while (temp != nullptr) {
        cout << temp->val;
        if (temp->next != nullptr) cout << " -> ";
        temp = temp->next;
    }
    cout << "\n";

    // Free remaining nodes
    while (head != nullptr) {
        ListNode* next = head->next;
        delete head;
        head = next;
    }

    return 0;
}
