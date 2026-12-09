
using Core.Domain;

namespace Core.Services;

public sealed class LoanService
{
    private const int MaxOpenLoans = 5;

    private readonly List<Loan> _loans = new();

    public IReadOnlyList<Loan> Loans =>
        _loans.AsReadOnly();

    public Loan IssueCopy(
        string loanId,
        BookCopy copy,
        string readerId,
        DateTime issuedOn)
    {
        if (string.IsNullOrWhiteSpace(readerId))
            throw new ArgumentException(
                "ID читача не може бути порожнім",
                nameof(readerId));

        readerId = readerId.Trim();

        int openLoans = _loans.Count(loan =>
            loan.ReaderId == readerId &&
            loan.Status == LoanStatus.Open);

        if (openLoans >= MaxOpenLoans)
            throw new InvalidOperationException(
                $"Читач {readerId} вже має {openLoans} " +
                "відкритих видач. Максимум — 5.");

        var loan = Loan.Open(
            loanId, copy, readerId, issuedOn);

        _loans.Add(loan);

        return loan;
    }
}
