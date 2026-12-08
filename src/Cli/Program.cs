
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;

var info = new
{
    Student = "Жук Веніамін",
    Group = "ФЕІ-34",
    OS = RuntimeInformation.OSDescription,
    OSVersion = Environment.OSVersion.ToString(),
    Architecture = RuntimeInformation.ProcessArchitecture.ToString(),
    DotNetVersion = Environment.Version.ToString(),
    Runtime = RuntimeInformation.FrameworkDescription,
    RID = RuntimeInformation.RuntimeIdentifier,
    BaseDirectory = AppContext.BaseDirectory,
    CurrentDirectory = Environment.CurrentDirectory,
    Domain = "Бібліотека",
    Entities = new[] { "Book", "BookCopy", "Reader", "Loan" },
    Purpose = "Облік видачі та повернення книг."
};

if (args.Contains("--json"))
{
    Console.WriteLine(JsonSerializer.Serialize(info, new JsonSerializerOptions
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    }));
}
else
{
    Console.WriteLine("CrossApp – практикум з кросплатформного програмування");
    Console.WriteLine($"Студент: {info.Student}, група {info.Group}");
    Console.WriteLine(new string('-', 60));

    Console.WriteLine($"ОС: {info.OS}");
    Console.WriteLine($"Версія ОС: {info.OSVersion}");
    Console.WriteLine($"Архітектура процесу: {info.Architecture}");
    Console.WriteLine($"Версія .NET (CLR): {info.DotNetVersion}");
    Console.WriteLine($"Runtime: {info.Runtime}");
    Console.WriteLine($"RID: {info.RID}");
    Console.WriteLine($"Каталог застосунку: {info.BaseDirectory}");
    Console.WriteLine($"Поточний каталог: {info.CurrentDirectory}");

    Console.WriteLine(new string('-', 60));
    Console.WriteLine($"Предметна область: {info.Domain}");
    Console.WriteLine($"Сутності: {string.Join(", ", info.Entities)}");
    Console.WriteLine($"Призначення: {info.Purpose}");
}
