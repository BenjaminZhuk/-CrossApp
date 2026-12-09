
using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

public sealed class InMemoryLibraryStore(
    IEnumerable<BookCopy>? seed = null) : ILibraryStore
{
    private readonly Dictionary<string, BookCopy> _items =
        (seed ?? []).ToDictionary(
            copy => copy.Id,
            StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<BookCopy> List() =>
        _items.Values.ToList().AsReadOnly();

    public BookCopy? GetById(string id) =>
        _items.GetValueOrDefault(id);

    public void Add(BookCopy item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (_items.ContainsKey(item.Id))
            throw new InvalidOperationException(
                $"Примірник з ID={item.Id} уже існує.");

        _items.Add(item.Id, item);
    }

    public void Update(BookCopy item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (!_items.ContainsKey(item.Id))
            throw new InvalidOperationException(
                $"Примірник з ID={item.Id} не знайдено.");

        _items[item.Id] = item;
    }

    public bool Remove(string id) =>
        _items.Remove(id);
}
