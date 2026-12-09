
using Core.Dto;
using System.Text.Json;

namespace Core.Import;

public static class BookJsonImporter
{
    public static ImportResult<BookDto> Load(string path)
    {
        var items = new List<BookDto>();
        var errors = new List<string>();

        try
        {
            using var document = JsonDocument.Parse(
                File.ReadAllText(path));

            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                errors.Add("JSON повинен містити масив книг.");
                return new ImportResult<BookDto>(items, errors);
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            int number = 0;

            foreach (var element in document.RootElement.EnumerateArray())
            {
                number++;

                try
                {
                    var book = element.Deserialize<BookDto>(options);

                    if (book is null ||
                        string.IsNullOrWhiteSpace(book.Id) ||
                        string.IsNullOrWhiteSpace(book.Isbn) ||
                        string.IsNullOrWhiteSpace(book.Title) ||
                        book.Year < 1450 ||
                        book.Year > DateTime.Now.Year)
                    {
                        errors.Add($"Запис {number}: некоректні дані книги");
                        continue;
                    }

                    items.Add(book);
                }
                catch (JsonException)
                {
                    errors.Add($"Запис {number}: неправильний формат даних");
                }
            }
        }
        catch (JsonException)
        {
            errors.Add("Некоректна структура JSON-файлу.");
        }

        return new ImportResult<BookDto>(items, errors);
    }
}
