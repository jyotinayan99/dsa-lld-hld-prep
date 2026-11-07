#include <iostream>
#include <vector>
#include <algorithm>
#include <climits>
using namespace std;

class Solution {
public:
    static long feasible(vector<int>& piles, int& t, int& h) {
        long ans = 0;

        for (const auto& pile : piles) {
            ans += ((long)pile + t - 1) / t;
        }

        return ans <= h;
    }

    int minEatingSpeed(vector<int>& piles, int h) {
        int low = 1;
        int high = *max_element(piles.begin(), piles.end());
        int ans = INT_MAX;

        while (low <= high) {
            int m = (low) + (high - low) / 2;

            if (feasible(piles, m, h)) {
                ans = m;
                high = m - 1;
            } else
                low = m + 1;
        }

        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<int> piles = {3, 6, 7, 11};
    int h = 8;

    Solution sol;
    int result = sol.minEatingSpeed(piles, h);

    cout << "Minimum eating speed: "
         << result << " bananas/hour\n";

    return 0;
}