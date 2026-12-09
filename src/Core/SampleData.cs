
using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IReadOnlyList<BookCopy> Books() =>
    [
        BookCopy.Create("BC-001", "9780141439518"),
        BookCopy.Create("BC-002", "9780451524935"),
        BookCopy.Create("BC-003", "9780743273565"),
        BookCopy.Create("BC-004", "9780141441146"),
        BookCopy.Create("BC-005", "9780140449136"),
        BookCopy.Create("BC-006", "9780547928227"),
        BookCopy.Create("BC-007", "9780061120084"),
        BookCopy.Create("BC-008", "9780141187761"),
        BookCopy.Create("BC-009", "9780141439600"),
        BookCopy.Create("BC-010", "9780142437247"),
        BookCopy.Create("BC-011", "9780141439518"),
        BookCopy.Create("BC-012", "9780451524935"),
        BookCopy.Create("BC-013", "9780743273565"),
        BookCopy.Create("BC-014", "9780141441146"),
        BookCopy.Create("BC-015", "9780140449136"),
        BookCopy.Create("BC-016", "9780547928227"),
        BookCopy.Create("BC-017", "9780061120084"),
        BookCopy.Create("BC-018", "9780141187761"),
        BookCopy.Create("BC-019", "9780141439600"),
        BookCopy.Create("BC-020", "9780142437247")
    ];
}
