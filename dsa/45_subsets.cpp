#include <iostream>
#include <vector>
using namespace std;

class Solution {
public:
    static void subsets(vector<int>& nums, int i, vector<vector<int>>& ans,
                        vector<int>& curr) {
        if (i == nums.size()) {
            ans.push_back(curr);
            return;
        }

        curr.push_back(nums[i]);
        subsets(nums, i + 1, ans, curr);
        curr.pop_back();
        subsets(nums, i + 1, ans, curr);
    }

    vector<vector<int>> subsets(vector<int>& nums) {
        vector<vector<int>> ans;
        vector<int> curr;
        subsets(nums, 0, ans, curr);
        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<int> nums = {1, 2, 3};

    Solution sol;
    vector<vector<int>> result = sol.subsets(nums);

    cout << "All subsets:\n";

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