#include <iostream>
#include <vector>
#include <string>
#include <algorithm>
#include <numeric>
using namespace std;

class Solution {
public:
    int characterReplacement(string s, int k) {
        vector<int> freq(26, 0);
        int l = 0;
        int ans = 0;

        for (int i = 0; i < s.size(); i++) {
            char c = s[i];
            freq[c - 'A']++;

            int max_el = *max_element(freq.begin(), freq.end());
            int sum = accumulate(freq.begin(), freq.end(), 0);

            int no_of_replacements = sum - max_el;

            if (no_of_replacements <= k)
                ans = max(ans, i - l + 1);
            else {
                freq[s[l] - 'A']--;
                l++;
            }
        }

        return ans;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    string s = "AABABBA";
    int k = 1;

    Solution sol;
    int result = sol.characterReplacement(s, k);

    cout << "Longest repeating character replacement: "
         << result << "\n";

    return 0;
}