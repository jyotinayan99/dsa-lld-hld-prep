
#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int minPathSum(vector<vector<int>>& grid) {
        int m = grid.size();
        if (m <= 0)
            return 0;
        int n = grid[0].size();

        vector<int> dp = grid[0];
        for (int i = 1; i < n; i++) {
            dp[i] += dp[i - 1];
        }

        for (int i = 1; i < m; i++) {
            dp[0] = grid[i][0] + dp[0];
            for (int j = 1; j < n; j++) {
                dp[j] = grid[i][j] + min(dp[j - 1], dp[j]);
            }
        }

        return dp[n - 1];
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    vector<vector<int>> grid = {
        {1, 3, 1},
        {1, 5, 1},
        {4, 2, 1}
    };

    Solution sol;
    int result = sol.minPathSum(grid);

    cout << "Minimum Path Sum: " << result << "\n";

    return 0;
}
