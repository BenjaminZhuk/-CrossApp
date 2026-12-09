
using Core.Domain;
using Core.Dto;
using Core.Import;

namespace Cli;

public static class ImportDomainDemo
{
    public static void Run()
    {
        Console.WriteLine("=== Імпорт DTO у доменну модель ===");

        var imported = BookCsvImporter.Load(
            Path.Combine("data", "sample.csv"));

        var books = imported.Items.ToList();

        // Навмисно некоректний DTO для перевірки інваріанту
        books.Add(new BookDto(
            "B-999", "", "Тестова книга", 2020));

        var source = new ImportResult<BookDto>(
            books, imported.Errors);

        var result = BookCopyMapper.Convert(source);

        foreach (var copy in result.Items)
            Console.WriteLine(copy);

        Console.WriteLine();
        Console.WriteLine($"Створено сутностей: {result.Items.Count}");
        Console.WriteLine($"Помилок: {result.Errors.Count}");

        foreach (var error in result.Errors)
            Console.WriteLine($"! {error}");
    }
}
