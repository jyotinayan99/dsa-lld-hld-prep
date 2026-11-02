
#include <iostream>
using namespace std;

struct TreeNode {
    int val;
    TreeNode *left;
    TreeNode *right;

    TreeNode() : val(0), left(nullptr), right(nullptr) {}
    TreeNode(int x) : val(x), left(nullptr), right(nullptr) {}
    TreeNode(int x, TreeNode *left, TreeNode *right)
        : val(x), left(left), right(right) {}
};

class Solution {
public:
    bool isValidNode(TreeNode* node, TreeNode* minNode, TreeNode* maxNode) {
        if (node == nullptr)
            return true;
        if (minNode != nullptr && node->val <= minNode->val)
            return false;
        if (maxNode != nullptr && node->val >= maxNode->val)
            return false;

        return isValidNode(node->left, minNode, node) &&
               isValidNode(node->right, node, maxNode);
    }

    bool isValidBST(TreeNode* root) {
        return isValidNode(root, nullptr, nullptr);
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Create binary tree:
    //       5
    //      / \
    //     3   7
    //    / \ / \
    //   2  4 6  8

    TreeNode* root = new TreeNode(5);
    root->left = new TreeNode(3);
    root->right = new TreeNode(7);
    root->left->left = new TreeNode(2);
    root->left->right = new TreeNode(4);
    root->right->left = new TreeNode(6);
    root->right->right = new TreeNode(8);

    Solution sol;
    bool result = sol.isValidBST(root);

    cout << "Is Valid BST: "
         << (result ? "true" : "false") << "\n";

    // Free allocated tree nodes
    delete root->left->left;
    delete root->left->right;
    delete root->right->left;
    delete root->right->right;
    delete root->left;
    delete root->right;
    delete root;

    return 0;
}
