
using Core.Dto;

namespace Core.Domain;

public sealed class BookCopy
{
    private bool _isIssued;

    public string Id { get; }
    public string Isbn { get; }
    public bool IsIssued => _isIssued;

    private BookCopy(string id, string isbn)
    {
        Id = id;
        Isbn = isbn;
        _isIssued = false;
    }

    public static BookCopy Create(string id, string isbn)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException(
                "ID примірника не може бути порожнім",
                nameof(id));

        if (string.IsNullOrWhiteSpace(isbn))
            throw new ArgumentException(
                "ISBN не може бути порожнім",
                nameof(isbn));

        return new BookCopy(id.Trim(), isbn.Trim());
    }

    public void Issue()
    {
        if (_isIssued)
            throw new InvalidOperationException(
                $"Примірник {Id} вже виданий");

        _isIssued = true;
    }

    public void Return()
    {
        if (!_isIssued)
            throw new InvalidOperationException(
                $"Примірник {Id} не був виданий");

        _isIssued = false;
    }

    public BookCopyDto ToDto() =>
        new(Id, Isbn, IsIssued);

    public static BookCopy FromDto(BookCopyDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var copy = Create(dto.Id, dto.Isbn);

        if (dto.IsIssued)
            copy.Issue();

        return copy;
    }

    public override string ToString() =>
        $"{Id} | ISBN: {Isbn} | " +
        $"Стан: {(IsIssued ? "Видано" : "Доступний")}";
}
