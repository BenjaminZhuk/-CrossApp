
using Core.Domain;

namespace Cli;

public static class DomainDemo
{
    public static void Run()
    {
        Console.WriteLine("=== Сценарій 1: успіх ===");

        var copy = BookCopy.Create(
            "BC-001", "9780141439518");

        DateTime issuedOn = new DateTime(2026, 12, 1);

        Console.WriteLine(copy);

        var loan = Loan.Open(
            "L-001", copy, "R-001", issuedOn);

        Console.WriteLine(loan);
        Console.WriteLine(copy);

        loan.Close(issuedOn.AddDays(7));

        Console.WriteLine(loan);
        Console.WriteLine(copy);

        Console.WriteLine();
        Console.WriteLine("=== Сценарій 2: порушення інваріантів ===");

        TryDo("Порожній ISBN", () =>
            BookCopy.Create("BC-002", ""));

        TryDo("Порожній ID", () =>
            BookCopy.Create("", "9780141439518"));

        TryDo("Повернення невиданого примірника", () =>
            copy.Return());

        var secondLoan = Loan.Open(
            "L-002", copy, "R-002", issuedOn);

        TryDo("Повторна видача примірника", () =>
            Loan.Open("L-003", copy, "R-003", issuedOn));

        TryDo("Некоректна дата повернення", () =>
            secondLoan.Close(issuedOn.AddDays(-1)));

        Console.WriteLine();
        Console.WriteLine("Стан після невдалих операцій:");
        Console.WriteLine(secondLoan);
        Console.WriteLine(copy);

        secondLoan.Close(issuedOn.AddDays(5));

        TryDo("Повторне закриття видачі", () =>
            secondLoan.Close(issuedOn.AddDays(6)));

        Console.WriteLine();
        Console.WriteLine("Остаточний стан:");
        Console.WriteLine(secondLoan);
        Console.WriteLine(copy);

        Console.WriteLine();
        Console.WriteLine("=== Перевірка DTO-мапінгу ===");

        var dto = copy.ToDto();
        var restoredCopy = BookCopy.FromDto(dto);

        Console.WriteLine($"DTO: {dto}");
        Console.WriteLine($"Відновлений примірник: {restoredCopy}");

        var loanDto = secondLoan.ToDto();
        var restoredLoan = Loan.FromDto(loanDto, restoredCopy);

        Console.WriteLine($"DTO видачі: {loanDto}");
        Console.WriteLine($"Відновлена видача: {restoredLoan}");
    }

    private static void TryDo(string title, Action action)
    {
        try
        {
            action();
            Console.WriteLine($"{title}: інваріант не спрацював!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"{title}: {ex.GetType().Name} — {ex.Message}");
        }
    }
}
