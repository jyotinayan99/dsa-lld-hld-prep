#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxProduct(vector<int>& nums) {
        int max_pos = nums[0];
        int max_neg = nums[0];
        int ans = max(max_pos, max_neg);

        for (int i = 1; i < nums.size(); i++) {
            if (nums[i] < 0)
                swap(max_pos, max_neg);

            max_pos = max(nums[i], max_pos * nums[i]);
            max_neg = min(nums[i], max_neg * nums[i]);
            ans = max(ans, max_pos);
        }

        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<int> nums = {2, 3, -2, 4};

    Solution sol;
    int result = sol.maxProduct(nums);

    cout << "Maximum product subarray: "
         << result << "\n";

    return 0;
}