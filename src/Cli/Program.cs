
using System.Runtime.InteropServices;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("CrossApp – практикум з кросплатформного програмування");
Console.WriteLine("Студент: Жук Веніамін, група ФЕІ-34");
Console.WriteLine(new string('-', 60));

Console.WriteLine($"ОС: {RuntimeInformation.OSDescription}");
Console.WriteLine($"Версія ОС: {Environment.OSVersion}");
Console.WriteLine($"Архітектура процесу: {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"Версія .NET (CLR): {Environment.Version}");
Console.WriteLine($"Runtime: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"RID: {RuntimeInformation.RuntimeIdentifier}");
Console.WriteLine($"Каталог застосунку: {AppContext.BaseDirectory}");
Console.WriteLine($"Поточний каталог: {Environment.CurrentDirectory}");

Console.WriteLine(new string('-', 60));
Console.WriteLine("Предметна область: Бібліотека");
Console.WriteLine("Сутності: Book, BookCopy, Reader, Loan");
Console.WriteLine("Призначення: облік видачі та повернення книг.");
