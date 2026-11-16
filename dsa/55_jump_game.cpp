#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    bool canJump(vector<int>& nums) {
        int max_reach = 0;

        for (int i = 0; i < nums.size(); i++) {
            if (i > max_reach)
                return false;

            max_reach = max(max_reach, i + nums[i]);
        }

        return max_reach >= nums.size() - 1;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<int> nums = {2, 3, 1, 1, 4};

    Solution sol;
    bool result = sol.canJump(nums);

    cout << "Can reach the last index: "
         << (result ? "true" : "false") << "\n";

    return 0;
}