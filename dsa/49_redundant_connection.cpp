#include <iostream>
#include <vector>
using namespace std;

class Solution {
public:
    static int find(int v, vector<int>& parent) {
        if (parent[v] == v)
            return v;

        return parent[v] = find(parent[v], parent);
    }

    vector<int> findRedundantConnection(vector<vector<int>>& edges) {
        int n = edges.size();
        vector<int> parent(n + 1);

        for (int i = 0; i <= n; i++)
            parent[i] = i;

        for (const auto& edge : edges) {
            int u = edge[0];
            int v = edge[1];

            int rootu = find(u, parent);
            int rootv = find(v, parent);

            if (rootv != rootu) {
                parent[rootu] = rootv;
            } else {
                return edge;
            }
        }

        return {};
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<vector<int>> edges = {
        {1, 2},
        {1, 3},
        {2, 3}
    };

    Solution sol;
    vector<int> result = sol.findRedundantConnection(edges);

    cout << "Redundant connection: ";

    if (!result.empty()) {
        cout << "[" << result[0] << ","
             << result[1] << "]";
    } else {
        cout << "None";
    }

    cout << "\n";

    return 0;
}