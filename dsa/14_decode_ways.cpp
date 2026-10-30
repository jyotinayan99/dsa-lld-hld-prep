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
    if (s.size() == 0 || s[0] == '0')
        return 0;
    int prev1 = 1;
    int prev2 = 1;

    for (int i = 1; i < s.size(); i++)
    {
        int curr = 0;
        int single_digit = (s[i] - '0');
        int double_digit = (s[i] - '0') + (s[i - 1] - '0') * 10;

        if (single_digit > 0)
            curr += prev1;
        if (double_digit >= 10 && double_digit <= 26)
            curr += prev2;

        prev2 = prev1;
        prev1 = curr;

        if (curr == 0)
            return 0;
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
