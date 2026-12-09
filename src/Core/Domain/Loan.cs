
using Core.Dto;

namespace Core.Domain;

public sealed class Loan
{
    private readonly BookCopy _copy;
    private DateTime? _returnedOn;
    private LoanStatus _status;

    public string Id { get; }
    public string CopyId => _copy.Id;
    public string ReaderId { get; }
    public DateTime IssuedOn { get; }
    public DateTime? ReturnedOn => _returnedOn;
    public LoanStatus Status => _status;

    private Loan(
        string id,
        BookCopy copy,
        string readerId,
        DateTime issuedOn)
    {
        Id = id;
        _copy = copy;
        ReaderId = readerId;
        IssuedOn = issuedOn;
        _returnedOn = null;
        _status = LoanStatus.Open;
    }

    public static Loan Open(
        string id,
        BookCopy copy,
        string readerId,
        DateTime issuedOn)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException(
                "ID видачі не може бути порожнім",
                nameof(id));

        ArgumentNullException.ThrowIfNull(copy);

        if (string.IsNullOrWhiteSpace(readerId))
            throw new ArgumentException(
                "ID читача не може бути порожнім",
                nameof(readerId));

        if (issuedOn == default)
            throw new ArgumentOutOfRangeException(
                nameof(issuedOn),
                "Некоректна дата видачі");

        if (copy.IsIssued)
            throw new InvalidOperationException(
                $"Примірник {copy.Id} вже виданий");

        copy.Issue();

        return new Loan(
            id.Trim(),
            copy,
            readerId.Trim(),
            issuedOn);
    }

    public void Close(DateTime returnedOn)
    {
        LoanStatus nextStatus = GetNextStatus(
            _status, LoanStatus.Closed);

        if (returnedOn < IssuedOn)
            throw new ArgumentOutOfRangeException(
                nameof(returnedOn),
                "Дата повернення не може бути раніше дати видачі");

        _copy.Return();
        _returnedOn = returnedOn;
        _status = nextStatus;
    }

    private static LoanStatus GetNextStatus(
        LoanStatus current,
        LoanStatus requested) =>
        (current, requested) switch
        {
            (LoanStatus.Open, LoanStatus.Closed)
                => LoanStatus.Closed,

            _ => throw new InvalidOperationException(
                $"Недопустимий перехід: {current} -> {requested}")
        };

    public LoanDto ToDto() =>
        new(Id, CopyId, ReaderId, IssuedOn, ReturnedOn);

    public static Loan FromDto(LoanDto dto, BookCopy copy)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(copy);

        if (dto.CopyId != copy.Id)
            throw new ArgumentException(
                "ID примірника не відповідає даним видачі");

        if (dto.ReturnedOn.HasValue &&
            dto.ReturnedOn.Value < dto.IssuedOn)
            throw new ArgumentOutOfRangeException(
                nameof(dto),
                "Некоректна дата повернення");

        var loan = Open(
            dto.Id, copy, dto.ReaderId, dto.IssuedOn);

        if (dto.ReturnedOn.HasValue)
            loan.Close(dto.ReturnedOn.Value);

        return loan;
    }

    public override string ToString() =>
        $"{Id} | Примірник: {CopyId} | " +
        $"Читач: {ReaderId} | " +
        $"Видано: {IssuedOn:dd.MM.yyyy} | " +
        $"Повернено: {ReturnedOn?.ToString("dd.MM.yyyy") ?? "-"} | " +
        $"Статус: {Status}";
}
