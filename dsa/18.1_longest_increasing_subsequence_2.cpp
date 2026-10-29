#include <iostream>
#include <vector>
#include <algorithm>

using namespace std;

class Solution
{
public:
      int lengthOfLIS(vector<int> &nums)
      {
            vector<int> seq;

            for (int i = 0; i < nums.size(); i++)
            {
                  auto it = lower_bound(seq.begin(), seq.end(), nums[i]);
                  if (it != seq.end())
                        *it = nums[i];
                  else
                        seq.push_back(nums[i]);
            }

            return seq.size();
      }
};

int main()
{
      Solution sol;
      vector<int> nums = {10, 9, 2, 5, 3, 7, 101, 18};
      int result = sol.lengthOfLIS(nums);
      cout << "Length of Longest Increasing Subsequence (O(n log n)): " << result << "\n";
      return 0;
}