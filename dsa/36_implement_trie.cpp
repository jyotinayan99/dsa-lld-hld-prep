
#include <iostream>
#include <vector>
#include <string>
using namespace std;

class TrieNode {
public:
    bool end_of_word;
    vector<TrieNode*> child;

    TrieNode() {
        end_of_word = false;
        child.resize(26, nullptr);
    }
};

class Trie {
private:
    TrieNode* head;

public:
    Trie() { head = new TrieNode(); }

    void insert(string word) {
        TrieNode* t = head;
        for (int i = 0; i < word.size(); i++) {
            char c = word[i];
            if (t->child[c-'a'] == nullptr) {
                t->child[c-'a'] = new TrieNode();
            }
            t = t->child[c-'a'];
        }
        t->end_of_word = true;
    }

    bool search(string word) {
        TrieNode* t = head;
        for (int i = 0; i < word.size(); i++) {
            char c = word[i];
            if (t->child[c-'a'] == nullptr)
                return false;
            t = t->child[c-'a'];
        }
        return t->end_of_word;
    }

    bool startsWith(string prefix) {
        TrieNode* t = head;
        for (int i = 0; i < prefix.size(); i++) {
            char c = prefix[i];
            if (t->child[c-'a'] == nullptr)
                return false;
            t = t->child[c-'a'];
        }
        return t != nullptr;
    }

    // Free dynamically allocated Trie nodes
    void deleteNodes(TrieNode* node) {
        if (node == nullptr)
            return;

        for (TrieNode* next : node->child) {
            deleteNodes(next);
        }

        delete node;
    }

    ~Trie() {
        deleteNodes(head);
    }
};

int main() {
    ios_base::sync_with_stdio(false);
    cin.tie(NULL);

    Trie trie;

    // Insert words into the Trie
    trie.insert("apple");

    cout << boolalpha;

    cout << "Search apple: "
         << trie.search("apple") << "\n";

    cout << "Search app: "
         << trie.search("app") << "\n";

    cout << "Starts with app: "
         << trie.startsWith("app") << "\n";

    trie.insert("app");

    cout << "Search app after insertion: "
         << trie.search("app") << "\n";

    return 0;
}
