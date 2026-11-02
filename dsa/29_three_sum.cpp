
#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<vector<int>> threeSum(vector<int>& nums) {
        if (nums.size() < 3)
            return {};

        vector<vector<int>> ans;
        sort(nums.begin(), nums.end());

        for (int i = 0; i < nums.size(); i++) {
            int a = nums[i];

            if (i > 0 && a == nums[i - 1])
                continue;

            int l = i + 1;
            int r = nums.size() - 1;

            while (l < r) {
                int sum = a + nums[l] + nums[r];
                if (sum == 0) {
                    ans.push_back({a, nums[l], nums[r]});
                    while (l < r && nums[l] == ans.back()[1])
                        l++;
                    while (l < r && nums[r] == ans.back()[2])
                        r--;
                } else {
                    if (sum < 0) {
                        l++;
                    } else if (sum > 0) {
                        r--;
                    }
                }
            }
        }

        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<int> nums = {-1, 0, 1, 2, -1, -4};

    Solution sol;
    vector<vector<int>> result = sol.threeSum(nums);

    cout << "Triplets with sum zero:\n";

    for (int i = 0; i < result.size(); i++) {
        cout << "[";
        for (int j = 0; j < result[i].size(); j++) {
            cout << result[i][j];
            if (j != result[i].size() - 1)
                cout << ", ";
        }
        cout << "]\n";
    }

    return 0;
}
