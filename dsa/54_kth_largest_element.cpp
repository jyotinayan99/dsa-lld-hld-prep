#include <iostream>
#include <vector>
#include <queue>
using namespace std;

class Solution {
public:
    struct compare {
        bool operator()(int& a, int& b) { return a > b; }
    };

    int findKthLargest(vector<int>& nums, int k) {
        if (nums.empty())
            return -1;

        priority_queue<int, vector<int>, compare> min_heap;

        for (int i = 0; i < nums.size(); i++) {
            if (min_heap.size() < k)
                min_heap.push(nums[i]);
            else {
                if (nums[i] > min_heap.top()) {
                    min_heap.pop();
                    min_heap.push(nums[i]);
                }
            }
        }

        return min_heap.top();
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<int> nums = {3, 2, 1, 5, 6, 4};
    int k = 2;

    Solution sol;
    int result = sol.findKthLargest(nums, k);

    cout << "Kth largest element: "
         << result << "\n";

    return 0;
}