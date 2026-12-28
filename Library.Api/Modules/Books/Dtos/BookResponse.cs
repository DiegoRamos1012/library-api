using Library.Api.Modules.Books.Domain.Enum;

namespace Library.Api.Modules.Books.Dtos;

public record BookResponse(
    Guid Id,
    string Title,
    string Author,
    string? Publisher,
    string? Description,
    string? Isbn,
    BookCategory Category,
    int TotalCopies,
    bool IsActive);
