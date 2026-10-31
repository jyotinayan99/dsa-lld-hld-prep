
#include <iostream>
#include <string>
#include <stack>
using namespace std;

class Solution {
public:
    bool isValid(string s) {
        stack<char> p;

        for (int i=0; i<s.size(); i++) {
            char c = s[i];
            if (c == '(' || c == '{' || c=='[') p.push(c);
            else {
               if (c == ')' && !p.empty() && p.top() == '(') p.pop();
               else if (c == '}' && !p.empty() && p.top() == '{') p.pop();
               else if (c == ']' && !p.empty() && p.top() == '[') p.pop();
               else return false;
            }
        }

        return p.empty();
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    string s = "({[]})";

    Solution sol;
    bool result = sol.isValid(s);

    cout << "Input: " << s << "\n";
    cout << "Valid Parentheses: "
         << (result ? "true" : "false") << "\n";

    return 0;
}
