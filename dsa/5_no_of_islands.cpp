#include <iostream>
#include <vector>
#include <unordered_set>

using namespace std;

void dfs(vector<vector<char>> &grid, int r, int c)
{
      int m = grid.size();
      if (m == 0)
            return;
      int n = grid[0].size();

      int dx[] = {-1, 0, 1, 0};
      int dy[] = {0, 1, 0, -1};

      grid[r][c] = '0';

      for (int i = 0; i < 4; i++)
      {
            int nx = r + dx[i];
            int ny = c + dy[i];

            if (nx >= 0 && nx < m && ny >= 0 && ny < n)
            {
                  if (grid[nx][ny] == '1')
                  {
                        dfs(grid, nx, ny);
                  }
            }
      }
}

int numIslands(vector<vector<char>> &grid)
{
      int no_of_islands = 0;
      int m = grid.size();
      if (m <= 0)
            return no_of_islands;
      int n = grid[0].size();

      for (int i = 0; i < m; i++)
      {
            for (int j = 0; j < n; j++)
            {
                  if (grid[i][j] == '1')
                  {
                        no_of_islands++;
                        dfs(grid, i, j);
                  }
            }
      }
      return no_of_islands;
}

int main()
{
      vector<vector<char>> grid = {
          {'1', '1', '0', '0', '0'},
          {'1', '1', '0', '0', '1'},
          {'0', '0', '1', '0', '0'},
          {'0', '0', '0', '1', '1'}};

      cout << numIslands(grid) << "\n";

      return 0;
}