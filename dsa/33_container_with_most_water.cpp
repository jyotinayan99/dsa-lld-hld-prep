
#include <iostream>
#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxArea(vector<int>& height) {
        if (height.size() <= 0)
            return 0;

        int ans = 0;
        int l = 0, r = height.size() - 1;

        while (l < r) {
            int curr = min(height[l], height[r]) * (r - l);
            if (height[l] < height[r])
                l++;
            else
                r--;
            ans = max(curr, ans);
        }

        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<int> height = {1, 8, 6, 2, 5, 4, 8, 3, 7};

    Solution sol;
    int result = sol.maxArea(height);

    cout << "Maximum Water Area: " << result << "\n";

    return 0;
}
