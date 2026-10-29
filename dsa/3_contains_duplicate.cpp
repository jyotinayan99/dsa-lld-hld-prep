#include <iostream>
#include <vector>
#include <unordered_set>

using namespace std;

bool containsDuplicate(const vector<int>& nums) {
    unordered_set<int> seen;
    for (auto n : nums) {
        if (seen.find(n) != seen.end()) {
            return true;
        }
        seen.insert(n);
    }
    return false;
}

int main() {
    vector<int> nums = {1, 2, 3, 1};
    bool result = containsDuplicate(nums);
    
    cout << "Contains Duplicate: " << (result ? "True" : "False") << endl;

    return 0;
}