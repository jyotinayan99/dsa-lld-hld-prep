#include <iostream>
#include <vector>
#include <stack>
using namespace std;

class Solution {
public:
    bool isBipartite(vector<vector<int>>& graph) {
        int n = graph.size();
        vector<int> color(n, -1);

        for (int i = 0; i < n; i++) {
            if (color[i] != -1)
                continue;

            stack<int> s;
            s.push(i);
            color[i] = 0;

            while (!s.empty()) {
                int t = s.top();
                s.pop();
                bool colort = color[t];

                for (auto v : graph[t]) {
                    if (color[v] == -1) {
                        color[v] = 1 - color[t];
                        s.push(v);
                    } else {
                        if (color[v] == color[t])
                            return false;
                    }
                }
            }
        }

        return true;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<vector<int>> graph = {
        {1, 2, 3},
        {0, 2},
        {0, 1, 3},
        {0, 2}
    };

    Solution sol;
    bool result = sol.isBipartite(graph);

    cout << "Is graph bipartite: "
         << (result ? "true" : "false") << "\n";

    return 0;
}