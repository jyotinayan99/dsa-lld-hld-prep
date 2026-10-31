#include <iostream>
#include <vector>
#include <stack>

using namespace std;

class Solution
{
public:
      vector<int> dailyTemperatures(vector<int> &temperatures)
      {
            int n = temperatures.size();
            vector<int> ans(n, 0);

            stack<int> s;
            for (int i = 0; i < n; i++)
            {
                  while (!s.empty() && temperatures[s.top()] < temperatures[i])
                  {
                        int j = s.top();
                        s.pop();
                        ans[j] = i - j;
                  }
                  s.push(i);
            }

            return ans;
      }
};

int main()
{
      ios_base::sync_with_stdio(false);
      cin.tie(NULL);

      Solution sol;
      vector<int> temperatures = {73, 74, 75, 71, 69, 72, 76, 73};

      vector<int> result = sol.dailyTemperatures(temperatures);
      cout << "Daily Temperatures Wait Days: ";
      for (int val : result)
      {
            cout << val << " ";
      }
      cout << "\n";

      return 0;
}