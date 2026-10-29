#include <algorithm>
#include <cassert>
#include <functional>
#include <iostream>
#include <queue>
#include <string>
#include <vector>
using namespace std;

bool canFinish(int n, const vector<vector<int>>& prerequisites) {
    vector<vector<int>> g(n); vector<int> state(n,0);
    for(const auto& e:prerequisites) g[e[1]].push_back(e[0]);
    function<bool(int)> visit=[&](int u) {
        if(state[u]==1) return false;
        if(state[u]==2) return true;
        state[u]=1;
        for(int v:g[u]) if(!visit(v)) return false;
        state[u]=2; return true;
    };
    for(int u=0;u<n;++u) if(!visit(u)) return false;
    return true;
}

int main() {
    assert(canFinish(2,{{1,0}})); assert(!canFinish(2,{{1,0},{0,1}})); assert(!canFinish(1,{{0,0}}));
    cout << "Checks passed\n";
}
