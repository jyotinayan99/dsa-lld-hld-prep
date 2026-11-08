#include <iostream>
#include <vector>
using namespace std;

class Solution {
public:
    static void findAllCombinations(vector<int>& candidates, int target,
                                    vector<vector<int>>& ans, vector<int>& curr,
                                    int i) {
        if (target == 0) {
            ans.push_back(curr);
            return;
        }

        if (target < 0 || i == candidates.size()) {
            return;
        }

        int ele = candidates[i];
        curr.push_back(ele);
        findAllCombinations(candidates, target - candidates[i], ans, curr, i);
        curr.pop_back();
        findAllCombinations(candidates, target, ans, curr, i + 1);
        return;
    }

    vector<vector<int>> combinationSum(vector<int>& candidates, int target) {
        vector<vector<int>> ans;
        vector<int> curr;
        findAllCombinations(candidates, target, ans, curr, 0);
        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<int> candidates = {2, 3, 6, 7};
    int target = 7;

    Solution sol;
    vector<vector<int>> result = sol.combinationSum(candidates, target);

    cout << "Combinations with target sum " << target << ":\n";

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