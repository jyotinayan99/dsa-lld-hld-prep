#include <iostream>
#include <vector>
using namespace std;

class Solution {
public:
    bool searchMatrix(vector<vector<int>>& matrix, int target) {
        int m = matrix.size();
        if (m <= 0)
            return false;
        int n = matrix[0].size();

        // row find
        int row = -1;
        int l = 0, r = m - 1;

        while (l <= r) {
            int mid = l + (r - l) / 2;

            if (matrix[mid][0] <= target && matrix[mid][n - 1] >= target) {
                row = mid;
                break;
            } else if (matrix[mid][n - 1] < target) {
                l = mid + 1;
            } else if (matrix[mid][0] > target) {
                // should be always valid considering the
                // sorting order of the matrix
                r = mid - 1;
            }
        }

        if (row == -1)
            return false;

        // col find, cols are sorted for the row not the cols themselves
        // so have to search in row-th row
        l = 0, r = n - 1;

        while (l <= r) {
            int m = l + (r - l) / 2;

            if (matrix[row][m] == target)
                return true;
            else if (matrix[row][m] < target)
                l = m + 1;
            else if (matrix[row][m] > target)
                r = m - 1;
        }

        return false;
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    vector<vector<int>> matrix = {
        {1, 3, 5, 7},
        {10, 11, 16, 20},
        {23, 30, 34, 60}
    };

    int target = 3;

    Solution sol;
    bool result = sol.searchMatrix(matrix, target);

    cout << "Target " << target << " found in matrix: "
         << (result ? "true" : "false") << "\n";

    return 0;
}