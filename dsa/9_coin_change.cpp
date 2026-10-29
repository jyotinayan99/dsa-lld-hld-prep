#include <algorithm>
#include <cassert>
#include <functional>
#include <iostream>
#include <queue>
#include <string>
#include <vector>
using namespace std;

int coinChange(const vector<int>& coins, int amount) {
    vector<int> dp(amount+1, amount+1); dp[0]=0;
    for(int a=1;a<=amount;++a) for(int c:coins)
        if(c<=a) dp[a]=min(dp[a],dp[a-c]+1);
    return dp[amount]>amount ? -1 : dp[amount];
}

int main() {
    assert(coinChange({1,2,5},11)==3); assert(coinChange({2},3)==-1); assert(coinChange({2},0)==0);
    cout << "Checks passed\n";
}
