
using Core.Dto;

namespace Core.Domain;

public static class BookCopyMapper
{
    public static ImportResult<BookCopy> Convert(
        ImportResult<BookDto> source)
    {
        var items = new List<BookCopy>();
        var errors = new List<string>(source.Errors);

        foreach (var book in source.Items)
        {
            try
            {
                var copy = BookCopy.Create(
                    $"COPY-{book.Id}", book.Isbn);

                items.Add(copy);
            }
            catch (ArgumentException ex)
            {
                errors.Add($"Книга {book.Id}: {ex.Message}");
            }
        }

        return new ImportResult<BookCopy>(items, errors);
    }
}
