using Cli;
using Core;
using Core.Dto;
using Core.Import;
using System.Text;
using System.Text.Json;


Console.OutputEncoding = Encoding.UTF8;

if (args.Contains("--loan-limit"))
{
    LoanLimitDemo.Run();
    return 0;
}

if (args.Contains("--import-domain"))
{
    ImportDomainDemo.Run();
    return 0;
}

if (args.Contains("--domain"))
{
    DomainDemo.Run();
    return 0;
}

// Інформація про середовище з попередніх лабораторних
if (args.Contains("--info") || args.Contains("--json"))
{
    var report = EnvironmentInfo.Collect();

    if (args.Contains("--json"))
        Console.WriteLine(JsonSerializer.Serialize(report));
    else
        Console.WriteLine(report);

    return 0;
}

Console.WriteLine("CrossApp - Бібліотека");
Console.WriteLine("Студент: Жук Веніамін, ФЕІ-34");
Console.WriteLine(new string('-', 60));

string path = args.Length > 0
    ? args[0]
    : Path.Combine("data", "sample.csv");

if (!File.Exists(path))
{
    Console.WriteLine($"Файл не знайдено: {Path.GetFullPath(path)}");
    return 1;
}


if (args.Contains("--mixed"))
{
    var mixed = MixedCsvImporter.Load(path);

    Console.WriteLine($"Книг: {mixed.Items.OfType<BookDto>().Count()}");
    Console.WriteLine($"Читачів: {mixed.Items.OfType<ReaderDto>().Count()}");

    foreach (var item in mixed.Items)
        Console.WriteLine(item);

    foreach (var error in mixed.Errors)
        Console.WriteLine($"! {error}");

    Console.WriteLine($"Прийнято: {mixed.Items.Count}");
    Console.WriteLine($"Пропущено: {mixed.Errors.Count}");

    return 0;
}


ImportResult<BookDto> result = Path.GetExtension(path).ToLowerInvariant() switch
{
    ".csv" => BookCsvImporter.Load(path),
    ".json" => BookJsonImporter.Load(path),
    _ => new ImportResult<BookDto>(
        Array.Empty<BookDto>(),
        new[] { "Непідтримуваний формат файлу" })
};

Console.WriteLine($"Файл: {path}");
Console.WriteLine($"Завантажено записів: {result.Items.Count}");
Console.WriteLine();

Console.WriteLine("Перші 5 записів:");

foreach (BookDto book in result.Items.Take(5))
{
    Console.WriteLine(
        $"{book.Id,-8} {book.Isbn,-15} {book.Title,-30} {book.Year}");
}

Console.WriteLine(new string('-', 60));
Console.WriteLine($"Пропущено рядків: {result.Errors.Count}");

foreach (string error in result.Errors)
{
    Console.WriteLine($"! {error}");
}

// Статистика імпорту
int total = result.Items.Count + result.Errors.Count;

double errorPercent = total > 0
    ? (double)result.Errors.Count / total * 100
    : 0;

Console.WriteLine(new string('-', 60));
Console.WriteLine(
    $"Усього: {total} | Прийнято: {result.Items.Count} | " +
    $"Пропущено: {result.Errors.Count} | Помилки: {errorPercent:F2}%");

return 0;
