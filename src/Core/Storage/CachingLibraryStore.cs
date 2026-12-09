
using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

public sealed class CachingLibraryStore(
    ILibraryStore inner) : ILibraryStore
{
    private readonly ILibraryStore _inner =
        inner ?? throw new ArgumentNullException(nameof(inner));

    private readonly Dictionary<string, BookCopy?> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    public int CacheHits { get; private set; }

    public int CacheMisses { get; private set; }

    public IReadOnlyList<BookCopy> List() =>
        _inner.List();

    public BookCopy? GetById(string id)
    {
        if (_cache.TryGetValue(id, out var cached))
        {
            CacheHits++;
            return cached;
        }

        CacheMisses++;

        var item = _inner.GetById(id);

        _cache[id] = item;

        return item;
    }

    public void Add(BookCopy item)
    {
        _inner.Add(item);

        _cache[item.Id] = item;
    }

    public void Update(BookCopy item)
    {
        _inner.Update(item);

        _cache[item.Id] = item;
    }

    public bool Remove(string id)
    {
        bool removed = _inner.Remove(id);

        _cache.Remove(id);

        return removed;
    }
}
