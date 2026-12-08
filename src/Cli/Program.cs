
using Core;
using System.Text;
using System.Text.Json;
using System.Text.Encodings.Web;

Console.OutputEncoding = Encoding.UTF8;

EnvironmentReport report = EnvironmentInfo.Collect();

if (args.Contains("--json"))
{
    Console.WriteLine(JsonSerializer.Serialize(report,
        new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        }));
}
else
{
    Console.WriteLine("CrossApp – інформація про середовище");
    Console.WriteLine("Студент: Жук Веніамін, група ФЕІ-34");
    Console.WriteLine(new string('-', 60));

    Console.WriteLine($"ОС: {report.OsDescription}");
    Console.WriteLine($"Версія ОС: {report.OsVersion}");
    Console.WriteLine($"Runtime: {report.FrameworkDescription}");
    Console.WriteLine($"Версія .NET: {report.DotNetVersion}");
    Console.WriteLine($"Архітектура: {report.ProcessArchitecture}");
    Console.WriteLine($"RID (визначено): {report.DetectedRid}");
    Console.WriteLine($"RID (від .NET): {report.ReportedRid}");
    Console.WriteLine($"Каталог застосунку: {report.BaseDirectory}");
    Console.WriteLine($"Поточний каталог: {report.CurrentDirectory}");
    Console.WriteLine($"Build target: {report.BuildNote}");
    Console.WriteLine(new string('-', 60));
    Console.WriteLine("Предметна область: Бібліотека");
    Console.WriteLine("Сутності: Book, BookCopy, Reader, Loan");
}
