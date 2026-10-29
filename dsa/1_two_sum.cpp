#include <iostream>
#include <vector>
#include <unordered_map>
using namespace std;

vector<int> twoSum(const vector<int> &nums, int target)
{
      unordered_map<int, int> valToIdx;
      for (int i = 0; i < nums.size(); ++i)
      {
            int complement = target - nums[i];
            if (valToIdx.find(complement) != valToIdx.end())
            {
                  return {valToIdx[complement], i};
            }
            valToIdx[nums[i]] = i;
      }
      return {};
}

int main()
{
      vector<int> nums = {2, 7, 11, 15};
      int target = 9;
      vector<int> result = twoSum(nums, target);

      cout << "Indices: ";
      for (int idx : result)
      {
            cout << idx << " ";
      }
      cout << endl;

      return 0;
}