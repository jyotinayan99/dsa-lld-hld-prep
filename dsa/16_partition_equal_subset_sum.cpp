#include <iostream>
#include <vector>
#include <numeric>

using namespace std;

class Solution
{
public:
      bool canPartition(vector<int> &nums)
      {
            if (nums.size() == 0)
                  return false;
            int sum = accumulate(nums.begin(), nums.end(), 0);
            if (sum % 2)
                  return false;

            int partitionSum = sum / 2;
            vector<bool> dp(partitionSum + 1, 0);
            dp[0] = true;

            for (int i = 0; i < nums.size(); i++)
            {
                  for (int j = partitionSum; j >= nums[i]; j--)
                  {
                        dp[j] = dp[j] || dp[j - nums[i]];
                  }
            }

            return dp[partitionSum];
      }
};

int main()
{
      ios_base::sync_with_stdio(false);
      cin.tie(NULL);

      Solution sol;
      vector<int> nums = {1, 5, 11, 5};

      if (sol.canPartition(nums))
      {
            cout << "Can be partitioned into two subsets of equal sum.\n";
      }
      else
      {
            cout << "Cannot be partitioned.\n";
      }

      return 0;
}