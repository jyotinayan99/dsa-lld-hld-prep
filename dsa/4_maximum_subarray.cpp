#include <algorithm>
#include <iostream>
#include <vector>
#include <unordered_set>

using namespace std;

int solve(const vector<int> &nums)
{
      int max_so_far = nums[0];
      int max_ending_here = max_so_far;

      for (int i = 1; i < nums.size(); i++)
      {
            max_ending_here = max(max_ending_here + nums[i], nums[i]);
            max_so_far = max(max_so_far, max_ending_here);
      }
      return max_so_far;
}

int main()
{



      vector<int> v = {1, 3, -4, -6, 7};
      cout << solve(v) << endl;

      return 0;
}