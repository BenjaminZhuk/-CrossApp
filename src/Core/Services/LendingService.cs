
using Core.Abstractions;
using Core.Domain;

namespace Core.Services;

public sealed class LendingService(ILibraryStore store)
{
    private readonly ILibraryStore _store =
        store ?? throw new ArgumentNullException(nameof(store));

    public BookCopy AddBook(string isbn)
    {
        var copy = BookCopy.Create(
            Guid.NewGuid().ToString("N")[..8],
            isbn);

        _store.Add(copy);

        return copy;
    }

    public void IssueCopy(string id)
    {
        var copy = _store.GetById(id)
            ?? throw new InvalidOperationException(
                $"Примірник з ID={id} не знайдено.");

        copy.Issue();

        _store.Update(copy);
    }

    public void ReturnCopy(string id)
    {
        var copy = _store.GetById(id)
            ?? throw new InvalidOperationException(
                $"Примірник з ID={id} не знайдено.");

        copy.Return();

        _store.Update(copy);
    }

    public IReadOnlyList<BookCopy> All() =>
        _store.List();

    public BookCopy? Find(string id) =>
        _store.GetById(id);
        
public IReadOnlyList<BookCopy> Search(
    Func<BookCopy, bool> predicate)
{
    ArgumentNullException.ThrowIfNull(predicate);

    return _store.List()
        .Where(predicate)
        .ToList()
        .AsReadOnly();
}

}
