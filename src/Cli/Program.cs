using Core.Abstractions;
using Core.Storage;
using Core.Services;
using Cli;
using Core;
using Core.Dto;
using Core.Import;
using System.Text;
using System.Text.Json;


Console.OutputEncoding = Encoding.UTF8;


if (args.Contains("--search"))
{
    ILibraryStore searchStore =
        new InMemoryLibraryStore(SampleData.Books());

    var searchService = new LendingService(searchStore);

    searchService.IssueCopy("BC-001");
    searchService.IssueCopy("BC-003");
    searchService.IssueCopy("BC-005");

    Console.WriteLine("=== Пошук через Func ===");

    var available = searchService.Search(
        copy => !copy.IsIssued);

    var issued = searchService.Search(
        copy => copy.IsIssued);

    var byIsbn = searchService.Search(
        copy => copy.Isbn == "9780141439518");

    Console.WriteLine();
    Console.WriteLine("=== Доступні примірники ===");

    foreach (var copy in available)
        Console.WriteLine(copy);

    Console.WriteLine($"Знайдено: {available.Count}");

    Console.WriteLine();
    Console.WriteLine("=== Видані примірники ===");

    foreach (var copy in issued)
        Console.WriteLine(copy);

    Console.WriteLine($"Знайдено: {issued.Count}");

    Console.WriteLine();
    Console.WriteLine("=== Пошук за ISBN ===");

    foreach (var copy in byIsbn)
        Console.WriteLine(copy);

    Console.WriteLine($"Знайдено: {byIsbn.Count}");

    return 0;
}



if (args.Contains("--cache"))
{
    Console.WriteLine("=== Декоратор кешування ===");

    ILibraryStore originalStore =
        new InMemoryLibraryStore(SampleData.Books());

    var cachedStore =
        new CachingLibraryStore(originalStore);

    var lendingService =
        new LendingService(cachedStore);

    Console.WriteLine("Перший пошук:");
    Console.WriteLine(lendingService.Find("BC-001"));

    Console.WriteLine("Повторний пошук:");
    Console.WriteLine(lendingService.Find("BC-001"));

    Console.WriteLine("Третій пошук:");
    Console.WriteLine(lendingService.Find("BC-001"));

    Console.WriteLine();

    Console.WriteLine(
        $"Влучання в кеш: {cachedStore.CacheHits}");

    Console.WriteLine(
        $"Промахи кешу: {cachedStore.CacheMisses}");

    return 0;
}


if (args.Contains("--library") || args.Contains("--file"))
{
    bool useFile = args.Contains("--file");

    string dataPath = Path.Combine(
        AppContext.BaseDirectory,
        "data",
        "catalog.json");

    ILibraryStore store = StoreFactory.Create(args);

    var service = new LendingService(store);

    Console.WriteLine("=== Сервісний шар бібліотеки ===");
    Console.WriteLine($"Сховище: {store.GetType().Name}");
    Console.WriteLine($"Записів до операцій: {service.All().Count}");

    if (useFile)
        Console.WriteLine($"Шлях до файлу: {dataPath}");

    Console.WriteLine();
    Console.WriteLine("=== Додавання примірника ===");

    var created = service.AddBook("9780141439518");
    Console.WriteLine(created);

    Console.WriteLine();
    Console.WriteLine("=== Видача примірника ===");

    service.IssueCopy(created.Id);
    Console.WriteLine(service.Find(created.Id));

    Console.WriteLine();
    Console.WriteLine("=== Повернення примірника ===");

    service.ReturnCopy(created.Id);
    Console.WriteLine(service.Find(created.Id));

    Console.WriteLine();
    Console.WriteLine("=== Пошук за ID ===");

    Console.WriteLine(service.Find(created.Id));

    Console.WriteLine();
    Console.WriteLine("=== Список примірників ===");

    foreach (var copy in service.All())
        Console.WriteLine(copy);

    Console.WriteLine($"Усього записів: {service.All().Count}");

    Console.WriteLine();
    Console.WriteLine("=== Сценарій відмови ===");

    try
    {
        service.IssueCopy("UNKNOWN-ID");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Помилка: {ex.Message}");
    }

    return 0;
}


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
