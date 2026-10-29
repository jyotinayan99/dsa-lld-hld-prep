#include <algorithm>
#include <cassert>
#include <functional>
#include <iostream>
#include <queue>
#include <string>
#include <vector>
using namespace std;

int numDecodings(const string &s)
{
    if (s.empty())
        return 0;
    int prev2 = 1, prev1 = s[0] != '0';
    for (int i = 1; i < (int)s.size(); ++i)
    {
        int cur = s[i] != '0' ? prev1 : 0;
        int pair = (s[i - 1] - '0') * 10 + s[i] - '0';
        if (pair >= 10 && pair <= 26)
            cur += prev2;
        prev2 = prev1;
        prev1 = cur;
    }
    return prev1;
}

int main()
{
    assert(numDecodings("226") == 3);
    assert(numDecodings("06") == 0);
    assert(numDecodings("10") == 1);
    assert(numDecodings("100") == 0);
    cout << "Checks passed\n";
}
