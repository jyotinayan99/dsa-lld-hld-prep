#include <algorithm>
#include <cassert>
#include <functional>
#include <iostream>
#include <queue>
#include <string>
#include <vector>
using namespace std;

int lengthOfLongestSubstring(const string& s) {
    vector<int> last(256,-1); int left=0,best=0;
    for(int right=0;right<(int)s.size();++right) {
        unsigned char ch=s[right]; left=max(left,last[ch]+1);
        last[ch]=right; best=max(best,right-left+1);
    }
    return best;
}

int main() {
    assert(lengthOfLongestSubstring("abba")==2); assert(lengthOfLongestSubstring("")==0); assert(lengthOfLongestSubstring("abcabcbb")==3);
    cout << "Checks passed\n";
}
