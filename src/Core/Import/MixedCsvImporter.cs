
using Core.Dto;
using System.Globalization;

namespace Core.Import;

public static class MixedCsvImporter
{
    public static ImportResult<object> Load(string path)
    {
        var items = new List<object>();
        var errors = new List<string>();

        string[] lines = File.ReadAllLines(path);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            if (string.IsNullOrWhiteSpace(line) ||
                line.StartsWith('#'))
                continue;

            string[] parts = line.Split(
                ';', StringSplitOptions.TrimEntries);

            object? item = parts switch
            {
                ["B", var id, var isbn, var title, var year]
                    when !string.IsNullOrWhiteSpace(id)
                    && !string.IsNullOrWhiteSpace(isbn)
                    && !string.IsNullOrWhiteSpace(title)
                    && int.TryParse(year, NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out int y)
                    && y >= 1450 && y <= DateTime.Now.Year
                    => new BookDto(id, isbn, title, y),

                ["R", var id, var name, var email]
                    when !string.IsNullOrWhiteSpace(id)
                    && !string.IsNullOrWhiteSpace(name)
                    => new ReaderDto(id, name,
                        string.IsNullOrWhiteSpace(email)
                            ? null : email),

                _ => null
            };

            if (item is null)
                errors.Add($"Рядок {i + 1}: некоректний запис");
            else
                items.Add(item);
        }

        return new ImportResult<object>(items, errors);
    }
}
