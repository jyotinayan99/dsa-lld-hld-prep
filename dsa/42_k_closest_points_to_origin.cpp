#include <iostream>
#include <vector>
#include <queue>
using namespace std;

class Solution {
public:
    static int dist(const vector<int>& a) {
        return a[0] * a[0] + a[1] * a[1];
    }

    struct compare {
        bool operator()(const vector<int>& a, const vector<int>& b) {
            return dist(a) < dist(b);
        }
    };

    vector<vector<int>> kClosest(vector<vector<int>>& points, int k) {
        priority_queue<vector<int>, vector<vector<int>>, compare> pq;

        for (int i = 0; i < k; i++) {
            pq.push(points[i]);
        }

        for (int i = k; i < points.size(); i++) {
            auto top = pq.top();

            if (dist(top) > dist(points[i])) {
                pq.pop();
                pq.push(points[i]);
            }
        }

        vector<vector<int>> ans;

        while (!pq.empty()) {
            ans.push_back(pq.top());
            pq.pop();
        }

        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<vector<int>> points = {
        {1, 3},
        {-2, 2}
    };

    int k = 1;

    Solution sol;
    vector<vector<int>> result = sol.kClosest(points, k);

    cout << "K closest points to origin: ";

    for (int i = 0; i < result.size(); i++) {
        cout << "[" << result[i][0] << ","
             << result[i][1] << "]";

        if (i != result.size() - 1)
            cout << " ";
    }

    cout << "\n";

    return 0;
}