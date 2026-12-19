#include <algorithm>
#include <cassert>
#include <functional>
#include <iostream>
#include <queue>
#include <string>
#include <vector>
using namespace std;

int orangesRotting(vector<vector<int>> &g)
{
    if (g.empty() || g[0].empty())
        return 0;
    int m = g.size(), n = g[0].size(), fresh = 0, minutes = 0;
    queue<pair<int, int>> q;
    for (int r = 0; r < m; ++r)
        for (int c = 0; c < n; ++c)
        {
            if (g[r][c] == 2)
                q.push({r, c});
            else if (g[r][c] == 1)
                ++fresh;
        }
    int dr[] = {-1, 0, 1, 0}, dc[] = {0, 1, 0, -1};
    while (fresh && !q.empty())
    {
        int count = q.size();
        ++minutes;
        while (count--)
        {
            const auto cell = q.front();
            const int r = cell.first;
            const int c = cell.second;
            q.pop();
            for (int k = 0; k < 4; ++k)
            {
                int x = r + dr[k], y = c + dc[k];
                if (x >= 0 && y >= 0 && x < m && y < n && g[x][y] == 1)
                {
                    g[x][y] = 2;
                    --fresh;
                    q.push({x, y});
                }
            }
        }
    }
    return fresh ? -1 : minutes;
}

int main()
{
    vector<vector<int>> g = {{2, 1, 1}, {1, 1, 0}, {0, 1, 1}};
    assert(orangesRotting(g) == 4);
    g = {{0, 1}};
    assert(orangesRotting(g) == -1);
    g = {{0}};
    assert(orangesRotting(g) == 0);
    cout << "Checks passed\n";
}
