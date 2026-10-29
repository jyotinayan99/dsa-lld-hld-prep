#include <algorithm>
#include <cassert>
#include <functional>
#include <iostream>
#include <queue>
#include <string>
#include <vector>
using namespace std;

vector<int> productExceptSelf(const vector<int>& a) {
    vector<int> out(a.size(), 1);
    int prefix=1, suffix=1;
    for (size_t i=0;i<a.size();++i) { out[i]=prefix; prefix*=a[i]; }
    for (int i=(int)a.size()-1;i>=0;--i) { out[i]*=suffix; suffix*=a[i]; }
    return out;
}

int main() {
    assert((productExceptSelf({1,2,3,4})==vector<int>{24,12,8,6})); assert((productExceptSelf({0,2,0})==vector<int>{0,0,0}));
    cout << "Checks passed\n";
}
