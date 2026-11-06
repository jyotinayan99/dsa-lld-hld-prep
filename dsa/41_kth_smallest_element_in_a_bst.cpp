#include <iostream>
using namespace std;

// Definition for a binary tree node
struct TreeNode {
    int val;
    TreeNode* left;
    TreeNode* right;

    TreeNode() : val(0), left(nullptr), right(nullptr) {}

    TreeNode(int x) : val(x), left(nullptr), right(nullptr) {}

    TreeNode(int x, TreeNode* left, TreeNode* right)
        : val(x), left(left), right(right) {}
};

class Solution {
public:
    TreeNode* traverse(TreeNode* node, int& k) {
        if (node == nullptr)
            return nullptr;

        TreeNode* left = traverse(node->left, k);
        if (left != nullptr)
            return left;

        if (--k == 0)
            return node;

        return traverse(node->right, k);
    }

    int kthSmallest(TreeNode* root, int k) {
        TreeNode* result = traverse(root, k);
        return result->val;
    }
};

// Function to delete the binary tree
void deleteTree(TreeNode* root) {
    if (root == nullptr)
        return;

    deleteTree(root->left);
    deleteTree(root->right);
    delete root;
}

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Example input
    //       3
    //      / \
    //     1   4
    //      \
    //       2

    TreeNode* root = new TreeNode(3);
    root->left = new TreeNode(1);
    root->right = new TreeNode(4);
    root->left->right = new TreeNode(2);

    int k = 1;

    Solution sol;
    int result = sol.kthSmallest(root, k);

    cout << "Kth smallest element in BST: "
         << result << "\n";

    // Free allocated memory
    deleteTree(root);

    return 0;
}