#include <iostream>
#include <vector>
#include <stack>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxAreaOfIsland(vector<vector<int>>& grid) {
        int m = grid.size();
        if (m <= 0)
            return 0;
        int n = grid[0].size();

        int max_area = 0;
        vector<pair<int, int>> dx = {{0, 1}, {1, 0}, {-1, 0}, {0, -1}};

        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                if (grid[i][j] == 0)
                    continue;

                stack<pair<int, int>> s;
                s.push({i, j});
                int curr_area = 1;
                grid[i][j] = 0;

                while (!s.empty()) {
                    const auto cell = s.top();
                    const int x = cell.first;
                    const int y = cell.second;
                    s.pop();

                    for (int k = 0; k < 4; k++) {
                        int nx = x + dx[k].first;
                        int ny = y + dx[k].second;

                        if (nx >= 0 && ny >= 0 && nx < m && ny < n &&
                            grid[nx][ny] == 1) {
                            grid[nx][ny] = 0;
                            s.push({nx, ny});
                            curr_area++;
                        }
                    }
                }

                max_area = max(max_area, curr_area);
            }
        }

        return max_area;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<vector<int>> grid = {
        {0, 0, 1, 0, 0},
        {1, 1, 1, 0, 0},
        {0, 1, 0, 0, 1},
        {0, 0, 0, 1, 1}
    };

    Solution sol;
    int result = sol.maxAreaOfIsland(grid);

    cout << "Maximum area of island: " << result << "\n";

    return 0;
}