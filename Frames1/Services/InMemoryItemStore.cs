using Frames1.Exceptions;
using System.Collections.Concurrent;
using Frames1.Models;

namespace Frames1.Services;

public class InMemoryItemStore : ItemStore
{
    private readonly ConcurrentDictionary<int, Item> _items = new();
    private int _nextId = 1;

    public IEnumerable<Item> GetAll() => _items.Values;

    public Item Get(int id)
    {
        if (_items.TryGetValue(id, out var item))
            return item;
        throw new ItemNotFoundException(id);
    }

    public Item Add(Item item)
    {
        var id = Interlocked.Increment(ref _nextId);
        item.Id = id;
        _items[id] = item;
        return item;
    }
}