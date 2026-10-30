#include <iostream>
#include <vector>
#include <queue>
#include <unordered_map>
#include <utility>

using namespace std;

class Solution {
public:
    struct compare {
        bool operator()(const pair<int, int>& a, const pair<int, int>& b) {
            return a.second > b.second;
        }
    };

    vector<int> topKFrequent(vector<int>& nums, int k) {
        unordered_map<int, int> m;
        for (int i = 0; i < nums.size(); i++) {
            m[nums[i]]++;
        }

        priority_queue<pair<int, int>, vector<pair<int, int>>, compare> pq;
        for (auto it = m.begin(); it != m.end(); it++) {
            if (pq.size() < k) {
                pq.push({it->first, it->second});
            } else {
                if (it->second > pq.top().second) {
                    pq.pop();
                    pq.push({it->first, it->second});
                }
            }
        }

        vector<int> result;
        while (!pq.empty()) {
            result.push_back(pq.top().first);
            pq.pop();
        }

        return result;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    Solution sol;
    vector<int> nums = {1, 1, 1, 2, 2, 3};
    int k = 2;

    vector<int> result = sol.topKFrequent(nums, k);
    cout << "Top " << k << " Frequent Elements: ";
    for (int val : result) {
        cout << val << " ";
    }
    cout << "\n";

    return 0;
}