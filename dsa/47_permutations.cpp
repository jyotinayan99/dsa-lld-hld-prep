#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    static void findAll(vector<int>& nums, vector<vector<int>>& ans,
                        vector<int>& curr, int i) {
        if (i == nums.size()) {
            ans.push_back(curr);
            return;
        }

        for (int j = i; j < nums.size(); j++) {
            curr.push_back(nums[j]);
            swap(nums[j], nums[i]);
            findAll(nums, ans, curr, i + 1);
            swap(nums[j], nums[i]);
            curr.pop_back();
        }
    }

    vector<vector<int>> permute(vector<int>& nums) {
        vector<vector<int>> ans;
        vector<int> curr;
        findAll(nums, ans, curr, 0);
        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<int> nums = {1, 2, 3};

    Solution sol;
    vector<vector<int>> result = sol.permute(nums);

    cout << "All permutations:\n";

    for (int i = 0; i < result.size(); i++) {
        cout << "[";

        for (int j = 0; j < result[i].size(); j++) {
            cout << result[i][j];

            if (j != result[i].size() - 1)
                cout << ",";
        }

        cout << "]\n";
    }

    return 0;
}