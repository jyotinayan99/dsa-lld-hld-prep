#include <iostream>
#include <vector>
#include <queue>

using namespace std;

class Solution
{
public:
      static bool isValid(int r, int c, int m, int n)
      {
            return r >= 0 && c >= 0 && r < m && c < n;
      }

      vector<vector<int>> pacificAtlantic(vector<vector<int>> &heights)
      {
            int m = heights.size();
            if (m == 0)
                  return {};
            int n = heights[0].size();

            vector<vector<bool>> pacificReach(m, vector<bool>(n, false));
            vector<vector<bool>> atlanticReach(m, vector<bool>(n, false));

            queue<pair<int, int>> pacific;
            queue<pair<int, int>> atlantic;

            int dx[] = {-1, 0, 1, 0};
            int dy[] = {0, 1, 0, -1};

            for (int i = 0; i < m; i++)
            {
                  pacific.push({i, 0});
                  atlantic.push({i, n - 1});
                  pacificReach[i][0] = true;
                  atlanticReach[i][n - 1] = true;
            }

            for (int i = 0; i < n; i++)
            {
                  pacific.push({0, i});
                  atlantic.push({m - 1, i});
                  pacificReach[0][i] = true;
                  atlanticReach[m - 1][i] = true;
            }

            while (!pacific.empty())
            {
                  const auto cell = pacific.front();
                  const int r = cell.first;
                  const int c = cell.second;
                  pacific.pop();
                  for (int i = 0; i < 4; i++)
                  {
                        int nx = r + dx[i];
                        int ny = c + dy[i];
                        if (isValid(nx, ny, m, n) && heights[nx][ny] >= heights[r][c] &&
                            pacificReach[nx][ny] == false)
                        {
                              pacificReach[nx][ny] = true;
                              pacific.push({nx, ny});
                        }
                  }
            }

            while (!atlantic.empty())
            {
                  const auto cell = atlantic.front();
                  const int r = cell.first;
                  const int c = cell.second;
                  atlantic.pop();
                  for (int i = 0; i < 4; i++)
                  {
                        int nx = r + dx[i];
                        int ny = c + dy[i];
                        if (isValid(nx, ny, m, n) && heights[nx][ny] >= heights[r][c] &&
                            atlanticReach[nx][ny] == false)
                        {
                              atlanticReach[nx][ny] = true;
                              atlantic.push({nx, ny});
                        }
                  }
            }

            vector<vector<int>> ans;
            for (int i = 0; i < m; i++)
            {
                  for (int j = 0; j < n; j++)
                  {
                        if (pacificReach[i][j] && atlanticReach[i][j])
                              ans.push_back({i, j});
                  }
            }
            return ans;
      }
};

int main()
{
      ios_base::sync_with_stdio(false);
      cin.tie(NULL);

      Solution sol;
      vector<vector<int>> heights = {
          {1, 2, 2, 3, 5},
          {3, 2, 3, 4, 4},
          {2, 4, 5, 3, 1},
          {6, 7, 1, 4, 5},
          {5, 1, 1, 2, 4}};

      vector<vector<int>> result = sol.pacificAtlantic(heights);
      cout << "Cells reaching both oceans:\n";
      for (auto &coord : result)
      {
            cout << "[" << coord[0] << ", " << coord[1] << "] ";
      }
      cout << "\n";

      return 0;
}