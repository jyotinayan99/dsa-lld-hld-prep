
#include <iostream>
#include <vector>
#include <string>
#include <unordered_map>
using namespace std;

class Solution {
public:
    vector<vector<string>> groupAnagrams(vector<string>& strs) {
        unordered_map<string, vector<string>> ans;
        for (auto str : strs) {
            string hashString = "";
            vector<int> hash(26, 0);
            for (int i = 0; i < str.size(); i++) {
                hash[str[i] - 'a']++;
            }
            for (int i = 0; i < 26; i++) {
                hashString += to_string(hash[i]) + '#';
            }
            ans[hashString].push_back(str);
        }

        vector<vector<string>> sol;
        for (auto it = ans.begin(); it != ans.end(); it++) {
            sol.push_back(it->second);
        }

        return sol;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<string> strs = {
        "eat", "tea", "tan", "ate", "nat", "bat"
    };

    Solution sol;
    vector<vector<string>> result = sol.groupAnagrams(strs);

    cout << "Grouped Anagrams:\n";

    for (int i = 0; i < result.size(); i++) {
        cout << "[";
        for (int j = 0; j < result[i].size(); j++) {
            cout << result[i][j];

            if (j != result[i].size() - 1)
                cout << ", ";
        }
        cout << "]\n";
    }

    return 0;
}
