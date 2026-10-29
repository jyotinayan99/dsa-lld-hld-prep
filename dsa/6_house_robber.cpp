#include <algorithm>
#include <iostream>
#include <vector>
#include <unordered_set>

using namespace std;

int rob(vector<int>& nums) {
        if (nums.size() <= 0) return 0;

        int state1 = nums[0];
        if (nums.size() == 1) return state1;
        
        int state2 = max(nums[0], nums[1]);

        for (int i=2; i<nums.size(); i++) {
            int temp = state2;
            state2 = max(state1 + nums[i], state2);
            state1 = temp;
        }
        return state2;
    }
    
int main() {
    vector<int> nums = {2, 7, 9, 3, 1};
    cout << rob(nums) << "\n";
    return 0;
}
