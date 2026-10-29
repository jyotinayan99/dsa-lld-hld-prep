#include <algorithm>
#include <cassert>
#include <functional>
#include <iostream>
#include <queue>
#include <string>
#include <vector>
using namespace std;

int uniquePaths(int m,int n) {
    if(m<=0 || n<=0) return 0;
    vector<int> dp(n,1);
    for(int r=1;r<m;++r) for(int c=1;c<n;++c) dp[c]+=dp[c-1];
    return dp[n-1];
}

int main() {
    assert(uniquePaths(3,7)==28); assert(uniquePaths(1,5)==1); assert(uniquePaths(1,1)==1);
    cout << "Checks passed\n";
}
