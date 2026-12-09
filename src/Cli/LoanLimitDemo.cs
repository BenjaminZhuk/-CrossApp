
using Core.Domain;
using Core.Services;

namespace Cli;

public static class LoanLimitDemo
{
    public static void Run()
    {
        Console.WriteLine("=== Перевірка ліміту видач ===");

        var service = new LoanService();

        string readerId = "R-001";
        DateTime issuedOn = new DateTime(2026, 12, 1);

        for (int i = 1; i <= 6; i++)
        {
            var copy = BookCopy.Create(
                $"BC-{i:D3}", "9780141439518");

            try
            {
                var loan = service.IssueCopy(
                    $"L-{i:D3}", copy, readerId, issuedOn);

                Console.WriteLine(
                    $"Видача {i}: успішно");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(
                    $"Видача {i}: {ex.Message}");

                Console.WriteLine(
                    $"Стан примірника: {copy}");
            }
        }

        Console.WriteLine();
        Console.WriteLine(
            $"Активних видач: {service.Loans.Count(
                l => l.Status == LoanStatus.Open)}");

        Console.WriteLine();
        Console.WriteLine("=== Повернення та нова видача ===");

        service.Loans[0].Close(issuedOn.AddDays(1));

        var newCopy = BookCopy.Create(
            "BC-007", "9780141439518");

        service.IssueCopy(
            "L-007", newCopy, readerId,
            issuedOn.AddDays(1));

        Console.WriteLine("Нова видача після повернення: успішно");

        Console.WriteLine(
            $"Активних видач: {service.Loans.Count(
                l => l.Status == LoanStatus.Open)}");
    }
}
