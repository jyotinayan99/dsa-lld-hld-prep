#include <cassert>
#include <functional>
#include <iostream>
#include <queue>
#include <string>
#include <vector>
using namespace std;

int findCircleNum(const vector<vector<int>>& connected) {
    int n=connected.size(), count=0; vector<bool> seen(n,false);
    function<void(int)> dfs=[&](int u) {
        seen[u]=true;
        for(int v=0;v<n;++v) if(connected[u][v] && !seen[v]) dfs(v);
    };
    for(int u=0;u<n;++u) if(!seen[u]) { ++count; dfs(u); }
    return count;
}

int main() {
    assert(findCircleNum({{1,1,0},{1,1,0},{0,0,1}})==2); assert(findCircleNum({{1}})==1);
    cout << "Checks passed\n";
}
