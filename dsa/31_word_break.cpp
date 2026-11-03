
#include <iostream>
#include <vector>
#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool wordBreak(string s, vector<string>& wordDict) {
        int n = s.size();
        vector<bool> dp(n + 1, false);
        dp[0] = true;

        unordered_set<string> words(wordDict.begin(), wordDict.end());
        for (int i = 1; i <= n; i++) {
            dp[i] = false;
            for (int j = 0; j < i; j++) {
                if (dp[j] && words.find(s.substr(j, i-j)) != words.end()) {
                    dp[i] = true;
                    break;
                }
            }
        }

        return dp[n];
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example: "leetcode" = "leet" + "code"
    string s = "leetcode";
    vector<string> wordDict = {"leet", "code"};

    Solution sol;
    bool result = sol.wordBreak(s, wordDict);

    cout << "Word Break Possible: "
         << (result ? "true" : "false") << "\n";

    return 0;
}
