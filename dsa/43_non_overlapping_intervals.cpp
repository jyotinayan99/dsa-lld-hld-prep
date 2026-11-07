#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    static bool f(vector<int>& a, vector<int>& b) {
        if (a[1] == b[1])
            return a[0] < b[0];
        return a[1] < b[1];
    }

    int eraseOverlapIntervals(vector<vector<int>>& intervals) {
        sort(intervals.begin(), intervals.end(), f);
        int ans = 0;
        int start = intervals[0][0], end = intervals[0][1];

        for (int i = 1; i < intervals.size(); i++) {
            int start_new = intervals[i][0];
            int end_new = intervals[i][1];

            if (start_new < end) {
                ans++;
            } else {
                start = start_new;
                end = end_new;
            }
        }

        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<vector<int>> intervals = {
        {1, 2},
        {2, 3},
        {3, 4},
        {1, 3}
    };

    Solution sol;
    int result = sol.eraseOverlapIntervals(intervals);

    cout << "Minimum intervals to remove: "
         << result << "\n";

    return 0;
}