#include <iostream>
#include <vector>
#include <algorithm>

using namespace std;

class Solution
{
public:
    int lengthOfLIS(vector<int> &nums)
    {
        int n = nums.size();
        if (n == 0)
            return 0;

        vector<int> dp(n + 1, 1);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < i; j++)
            {
                if (nums[i] > nums[j])
                    dp[i] = max(1 + dp[j], dp[i]);
            }
        }
        return *max_element(dp.begin(), dp.end());
    }
};

int main()
{
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    Solution sol;
    vector<int> nums = {10, 9, 2, 5, 3, 7, 101, 18};
    int result = sol.lengthOfLIS(nums);

    cout << "Length of Longest Increasing Subsequence: " << result << "\n";

    return 0;
}