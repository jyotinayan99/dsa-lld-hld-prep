#include <iostream>
#include <vector>
#include <queue>
#include <unordered_map>

using namespace std;

class Solution
{
public:
      vector<int> findOrder(int numCourses, vector<vector<int>> &prerequisites)
      {
            unordered_map<int, vector<int>> graph;
            vector<int> inDegree(numCourses, 0);
            vector<int> order;

            for (int i = 0; i < prerequisites.size(); i++)
            {
                  int u = prerequisites[i][0];
                  int v = prerequisites[i][1];
                  graph[v].push_back(u);
                  inDegree[u]++;
            }

            queue<int> q;
            for (int i = 0; i < numCourses; i++)
            {
                  if (inDegree[i] == 0)
                        q.push(i);
            }

            int processed = 0;
            while (!q.empty())
            {
                  int u = q.front();
                  q.pop();
                  processed++;
                  order.push_back(u);

                  for (auto v : graph[u])
                  {
                        inDegree[v]--;
                        if (inDegree[v] == 0)
                              q.push(v);
                  }
            }

            if (processed != numCourses)
                  return {};
            return order;
      }
};

int main()
{
      ios_base::sync_with_stdio(false);
      cin.tie(NULL);

      freopen("input.txt", "r", stdin);
      freopen("output.txt", "w", stdout);

      int numCourses = 4;
      vector<vector<int>> prerequisites = {{1, 0}, {2, 0}, {3, 1}, {3, 2}};

      Solution sol;
      vector<int> result = sol.findOrder(numCourses, prerequisites);

      cout << "Course Order: ";
      for (int course : result)
      {
            cout << course << " ";
      }
      cout << "\n";

      return 0;
}