namespace LRUCache;

public interface ICache<TKey, TValue>
{
      public bool TryGet(TKey key, out TValue? value);
      public void Put(TKey key, TValue value);
}

public class LRUCache<TKey, TValue> : ICache<TKey, TValue> where TKey : notnull
{
      private Dictionary<TKey, LinkedListNode<(TKey Key, TValue Value)>> _map = [];
      private LinkedList<(TKey Key, TValue Value)> _list = [];
      private int _capacity;

      public LRUCache(int capacity)
      {
            if (capacity <= 0)
                  throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");

            _capacity = capacity;
      }

      public int Count => _map.Count;

      public bool TryGet(TKey key, out TValue? value)
      {
            ArgumentNullException.ThrowIfNull(key);

            if (!_map.TryGetValue(key, out var node))
            {
                  value = default(TValue);
                  return false;
            }

            _list.Remove(node);
            _list.AddFirst(node);
            value = node.Value.Value;
            return true;
      }

      public void Put(TKey key, TValue value)
      {
            ArgumentNullException.ThrowIfNull(key);

            if (_map.TryGetValue(key, out var node))
            {
                  node.Value = (key, value);
                  _list.Remove(node);
                  _list.AddFirst(node);
                  return;
            }

            if (_map.Count == _capacity)
            {
                  var lastNode = _list.Last;
                  if (lastNode is not null)
                        _map.Remove(lastNode.Value.Key);
                  _list.RemoveLast();
            }

            var newNode = _list.AddFirst((key, value));
            _map[key] = newNode;
      }
}
