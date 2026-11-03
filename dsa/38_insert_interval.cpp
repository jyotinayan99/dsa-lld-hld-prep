
#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<vector<int>> insert(vector<vector<int>>& intervals,
                               vector<int>& newInterval) {
        vector<vector<int>> ans;
        int i = 0;
        int n = intervals.size();

        while (i < n && newInterval[0] > intervals[i][1]) {
            ans.push_back(intervals[i++]);
        }

        while (i < n && newInterval[1] >= intervals[i][0]) {
            newInterval[0] = min(newInterval[0], intervals[i][0]);
            newInterval[1] = max(newInterval[1], intervals[i][1]);
            i++;
        }
        ans.push_back(newInterval);

        while (i < n) {
            ans.push_back(intervals[i++]);
        }

        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<vector<int>> intervals = {
        {1, 3},
        {6, 9}
    };

    vector<int> newInterval = {2, 5};

    Solution sol;
    vector<vector<int>> result = sol.insert(intervals, newInterval);

    cout << "Intervals after insertion: ";

    for (int i = 0; i < result.size(); i++) {
        cout << "[" << result[i][0] << ","
             << result[i][1] << "]";

        if (i != result.size() - 1)
            cout << " ";
    }

    cout << "\n";

    return 0;
}
