
#include <iostream>
#include <vector>
#include <unordered_map>
#include <unordered_set>
#include <queue>
using namespace std;

class Node {
public:
    int val;
    vector<Node*> neighbors;

    Node() {
        val = 0;
        neighbors = vector<Node*>();
    }

    Node(int _val) {
        val = _val;
        neighbors = vector<Node*>();
    }

    Node(int _val, vector<Node*> _neighbors) {
        val = _val;
        neighbors = _neighbors;
    }
};

class Solution {
private:
    unordered_map<Node*, Node*> graph_map;

public:
    Node* cloneGraph(Node* node) {
        if (node == nullptr)
            return nullptr;

        if (graph_map.find(node) != graph_map.end())
            return graph_map[node];

        Node* clone = new Node(node->val);
        graph_map[node] = clone;

        for (auto neighbor : node->neighbors) {
            clone->neighbors.push_back(cloneGraph(neighbor));
        }

        return clone;
    }
};

// Print graph using BFS
void printGraph(Node* node) {
    if (node == nullptr)
        return;

    unordered_set<Node*> visited;
    queue<Node*> q;

    q.push(node);
    visited.insert(node);

    while (!q.empty()) {
        Node* curr = q.front();
        q.pop();

        cout << "Node " << curr->val << ": ";

        for (Node* neighbor : curr->neighbors) {
            cout << neighbor->val << " ";

            if (visited.find(neighbor) == visited.end()) {
                visited.insert(neighbor);
                q.push(neighbor);
            }
        }

        cout << "\n";
    }
}

// Free graph memory safely, including cycles
void deleteGraph(Node* node) {
    if (node == nullptr)
        return;

    unordered_set<Node*> visited;
    queue<Node*> q;
    vector<Node*> nodes;

    q.push(node);
    visited.insert(node);

    while (!q.empty()) {
        Node* curr = q.front();
        q.pop();

        nodes.push_back(curr);

        for (Node* neighbor : curr->neighbors) {
            if (visited.insert(neighbor).second) {
                q.push(neighbor);
            }
        }
    }

    for (Node* curr : nodes) {
        delete curr;
    }
}

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    // Create graph:
    // 1 ----- 2
    // |       |
    // |       |
    // 4 ----- 3

    Node* node1 = new Node(1);
    Node* node2 = new Node(2);
    Node* node3 = new Node(3);
    Node* node4 = new Node(4);

    node1->neighbors = {node2, node4};
    node2->neighbors = {node1, node3};
    node3->neighbors = {node2, node4};
    node4->neighbors = {node1, node3};

    Solution sol;
    Node* clonedGraph = sol.cloneGraph(node1);

    cout << "Original Graph:\n";
    printGraph(node1);

    cout << "\nCloned Graph:\n";
    printGraph(clonedGraph);

    deleteGraph(node1);
    deleteGraph(clonedGraph);

    return 0;
}
