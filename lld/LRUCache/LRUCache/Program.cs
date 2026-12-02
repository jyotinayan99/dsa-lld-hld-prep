using LRUCache;

var cache = new LRUCache<int, string>(3);

void Put(int key, string value)
{
    cache.Put(key, value);
    Console.WriteLine($"PUT({key}, {value})");
}

void Get(int key)
{
    if (cache.TryGet(key, out var value))
        Console.WriteLine($"GET({key}) => {value}");
    else
        Console.WriteLine($"GET({key}) => Cache Miss");
}

Console.WriteLine("=== LRU Cache Simulation ===");
Console.WriteLine("Capacity: 3\n");

// 1. Fill the cache
Put(1, "A");
Put(2, "B");
Put(3, "C");

// Order: [3, 2, 1]

// 2. Access the least recently used entry
Get(1);

// Order: [1, 3, 2]

// 3. Insert a new entry, evict key 2
Put(4, "D");

// Order: [4, 1, 3]

Get(2); // Cache Miss

// 4. Update an existing entry
Put(3, "X");

// Order: [3, 4, 1]

// 5. Insert another entry, evict key 1
Put(5, "E");

// Order: [5, 3, 4]

Get(1); // Cache Miss

// 6. Verify remaining entries
Get(3);
Get(4);
Get(5);

// Order: [5, 4, 3]

// 7. Verify capacity
Console.WriteLine($"\nCache Count: {cache.Count}");