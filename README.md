
# CrossApp

Наскрізний проєкт з кросплатформного програмування.

Студент: Жук Веніамін  
Група: ФЕІ-34

## Предметна область — Бібліотека

Основні сутності:

- Book — видання книги.
- BookCopy — примірник книги.
- Reader — читач.
- Loan — видача книги.

Призначення: автоматизація обліку видачі та повернення книг читачами бібліотеки.

## Середовище розробки

- ОС: Windows x64
- .NET SDK: 10.0.404
- Runtime: .NET 10.0.15
- RID: win-x64
- Редактор: Visual Studio Code
- Git: 2.51.0

## Компіляція та запуск

```bash
dotnet build
dotnet run --project src/Cli
```

## Запуск у форматі JSON

```bash
dotnet run --project src/Cli -- --json
```

## Self-contained публікація

```bash
dotnet publish src/Cli -c Release -r win-x64 --self-contained true
dotnet publish src/Cli -c Release -r linux-x64 --self-contained true
```

### Розміри опублікованих версій

| RID | Розмір |
|---|---:|
| win-x64 | 76,86 МіБ |
| linux-x64 | 78,85 МіБ |

## Лабораторна робота №1

- Налаштовано середовище розробки.
- Створено Git-репозиторій та Solution.
- Створено консольний застосунок Cli.
- Обрано предметну область «Бібліотека».
- Реалізовано виведення інформації про середовище виконання.
- Реалізовано підтримку аргументу --json.
- Виконано self-contained публікацію для Windows та Linux.
- Проведено порівняння розмірів опублікованих версій.



## Лабораторна робота №2

Створено бібліотеку Core та підключено її до Cli
за допомогою ProjectReference.

### Структура проєкту

    src/
    ├── Core/
    │   ├── Core.csproj
    │   ├── EnvironmentInfo.cs
    │   └── EnvironmentReport.cs
    └── Cli/
        ├── Cli.csproj
        └── Program.cs

Напрямок залежності: Cli → Core.

Core відповідає за отримання інформації про середовище,
а Cli — за форматування та виведення результатів.

### Multi-targeting

Бібліотека Core підтримує net8.0 та net10.0.
Консольний застосунок Cli використовує net10.0.
Реалізовано та перевірено умовну компіляцію.

### Компіляція та запуск

    dotnet build
    dotnet run --project src/Cli
    dotnet run --project src/Cli -- --json

### Публікація

    dotnet publish src/Cli -c Release -r win-x64 --self-contained true -o src/Cli/bin/publish/self-contained
    dotnet publish src/Cli -c Release -r win-x64 --self-contained false -o src/Cli/bin/publish/framework-dependent
    dotnet publish src/Cli -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o src/Cli/bin/publish/single-file
    dotnet publish src/Cli -c Release -r win-x64 --self-contained true -p:PublishTrimmed=true -o src/Cli/bin/publish/trimmed

### Результати порівняння публікацій

| RID | Режим | Розмір, МіБ | Файлів | Потрібен Runtime |
|---|---|---:|---:|---|
| win-x64 | Self-contained | 76.89 | 194 | Ні |
| win-x64 | Framework-dependent | 0.19 | 7 | Так |
| win-x64 | SingleFile | 70.17 | 3 | Ні |
| win-x64 | Trimmed | 19.56 | 35 | Ні |

Self-contained містить середовище виконання .NET.
Framework-dependent потребує встановленого .NET Runtime.

SingleFile об'єднує компоненти застосунку.
Trimmed видаляє невикористаний код.

Під час експерименту з PublishTrimmed отримано два
попередження IL2026. Запуск у режимі JSON спричинив
InvalidOperationException через вимкнення серіалізації
на основі рефлексії.

### Запланована структура Core

- Core/Dto — типи передачі даних.
- Core/Domain — доменні сутності.
- Core/Storage — реалізації сховищ.


## Лабораторна робота №3

Базові типи домену: records, pattern matching, імпорт CSV/JSON.

### Реалізовано

- BookDto — представлення даних книги.
- ReaderDto — представлення даних читача.
- ImportResult<T> — результат імпорту та список помилок.
- BookCsvImporter — імпорт книг із CSV.
- BookJsonImporter — імпорт книг із JSON.
- MixedCsvImporter — імпорт книг та читачів.
- Pattern matching для перевірки даних.
- Nullable reference types.
- Статистику імпорту.
- Обробку помилкових записів.

### Формат CSV

- Роздільник: крапка з комою.
- Кодування: UTF-8.
- Заголовок: id;isbn;title;year.
- Для змішаного імпорту: префікси B та R.
- Для числових значень: InvariantCulture.

### Команди запуску

    dotnet build
    dotnet run --project src/Cli -f net10.0
    dotnet run --project src/Cli -f net10.0 -- data/valid.csv
    dotnet run --project src/Cli -f net10.0 -- data/missing.csv
    dotnet run --project src/Cli -f net10.0 -- data/sample.json
    dotnet run --project src/Cli -f net10.0 -- data/mixed.csv --mixed

### Результати тестування

| Файл | Прийнято | Пропущено | Помилки |
|---|---:|---:|---:|
| sample.csv | 10 | 3 | 23.08% |
| valid.csv | 10 | 0 | 0% |
| sample.json | 3 | 2 | 40% |
| mixed.csv | 6 | 2 | 25% |

У змішаному файлі успішно імпортовано
3 книги та 3 читачів.

Логіку імпорту винесено до Core/Import.
Типи даних розміщено в Core/Dto.
Консольний застосунок відповідає за виведення результатів.


## Лабораторна робота №4

Доменна модель: сутності, інваріанти, інкапсуляція.

### Доменні сутності

- BookCopy — фізичний примірник книги.
- Loan — видача книги читачу.
- LoanStatus — стан видачі (Open, Closed).

### Реалізовані інваріанти

- ID примірника не може бути порожнім.
- ISBN не може бути порожнім.
- ID видачі не може бути порожнім.
- ID читача не може бути порожнім.
- Дата видачі повинна бути коректною.
- Не можна повторно видати примірник.
- Не можна повернути невиданий примірник.
- Дата повернення не може передувати даті видачі.
- Не можна повторно закрити видачу.
- Читач може мати максимум 5 відкритих видач
  у межах LoanService.

### Реалізовані механізми

- Інкапсуляція стану.
- Приватні конструктори.
- Статичні фабричні методи.
- Обробка винятків.
- Мапінг ToDto / FromDto.
- Захищена колекція видач.
- Enum та перевірка переходів через switch expression.

### Додаткові завдання

1. Перетворення імпортованих DTO на доменні сутності.
   Створено 10 сутностей, виявлено 4 помилки.

2. Обмеження кількості відкритих видач.
   П'ять видач успішні, шоста заблокована.
   Після повернення дозволено нову видачу.

3. Реалізовано LoanStatus та перевірку переходів.
   Дозволений перехід: Open -> Closed.
   Повторне закриття заборонено.

### Команди запуску

    dotnet build
    dotnet run --project src/Cli -f net10.0 -- --domain
    dotnet run --project src/Cli -f net10.0 -- --import-domain
    dotnet run --project src/Cli -f net10.0 -- --loan-limit

Доменна модель не залежить від консольного
інтерфейсу та файлової системи.


## Лабораторна робота №5

Сервісний шар: інтерфейси, два сховища, ручний DI.

### Архітектура

- ILibraryStore — інтерфейс сховища.
- InMemoryLibraryStore — сховище в оперативній пам'яті.
- FileLibraryStore — файлове сховище JSON.
- LendingService — сервісний шар бібліотеки.
- SampleData — 20 початкових примірників книг.
- CachingLibraryStore — декоратор кешування.
- StoreFactory — фабрика створення сховищ.

### Методи інтерфейсу

- List() — отримання списку примірників.
- GetById() — пошук за ідентифікатором.
- Add() — додавання примірника.
- Update() — оновлення примірника.
- Remove() — видалення примірника.

### Бізнес-операції

- AddBook() — додавання примірника книги.
- IssueCopy() — видача примірника.
- ReturnCopy() — повернення примірника.
- All() — отримання списку примірників.
- Find() — пошук за ID.
- Search() — пошук за заданою умовою.

### Реалізовані механізми

- Інверсія залежностей (DIP).
- Ручне впровадження залежностей (DI).
- Composition Root.
- Дві взаємозамінні реалізації сховища.
- Збереження та відновлення даних через DTO.
- Обробка винятків через try/catch.
- Відкладене завантаження даних.

### Додаткові завдання

1. Декоратор CachingLibraryStore з підрахунком
   влучань та промахів кешу.
2. Універсальний пошук через Func<BookCopy, bool>.
3. Фабрика StoreFactory.Create(args).

### Файлове сховище

Шлях до JSON-файлу:

src/Cli/bin/Debug/net10.0/data/catalog.json

Перший запуск: 0 -> 1 запис.
Повторний запуск: 1 -> 2 записи.

### Команди запуску

```powershell
dotnet build
dotnet run --project src/Cli -f net10.0 -- --library
dotnet run --project src/Cli -f net10.0 -- --file
dotnet run --project src/Cli -f net10.0 -- --cache
dotnet run --project src/Cli -f net10.0 -- --search
```

Сервісний шар залежить лише від інтерфейсу ILibraryStore.
Контейнер Microsoft.Extensions.DependencyInjection
не використовується.
