
#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<vector<int>> merge(vector<vector<int>>& intervals) {
        if (intervals.size() == 0)
            return {};

        vector<vector<int>> ans;
        sort(intervals.begin(), intervals.end());
        ans.push_back(intervals[0]);

        for (int i = 1; i < intervals.size(); i++) {
            if (intervals[i][0] <= ans.back()[1]) {
                ans.back()[1] = max(intervals[i][1], ans.back()[1]);
            } else {
                ans.push_back(intervals[i]);
            }
        }

        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Input intervals: [[1,3], [2,6], [8,10], [15,18]]
    vector<vector<int>> intervals = {
        {1, 3},
        {2, 6},
        {8, 10},
        {15, 18}
    };

    Solution sol;
    vector<vector<int>> result = sol.merge(intervals);

    cout << "Merged Intervals: ";

    for (int i = 0; i < result.size(); i++) {
        cout << "[" << result[i][0] << ","
             << result[i][1] << "]";

        if (i != result.size() - 1)
            cout << " ";
    }

    cout << "\n";

    return 0;
}
