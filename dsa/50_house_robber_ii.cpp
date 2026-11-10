#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    static int rob(vector<int>& nums, int start) {
        int n = nums.size();

        if (start > 1)
            n--;

        if (n < 0)
            return 0;

        int state1 = 0;
        int state2 = 0;

        for (int i = start; i < n; i++) {
            int temp = state2;
            state2 = max(state1 + nums[i], state2);
            state1 = temp;
        }

        return state2;
    }

    int rob(vector<int>& nums) {
        if (nums.size() == 1)
            return nums[0];

        if (nums.size() == 2)
            return max(nums[0], nums[1]);

        // Options for first
        int take = nums[0] + rob(nums, 2);
        int not_take = rob(nums, 1);

        return max(take, not_take);
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<int> nums = {2, 3, 2};

    Solution sol;
    int result = sol.rob(nums);

    cout << "Maximum amount that can be robbed: "
         << result << "\n";

    return 0;
}