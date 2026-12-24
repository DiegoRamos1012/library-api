using System.ComponentModel.DataAnnotations;
using Library.Api.Modules.Books.Domain.Enums;

namespace Library.Api.Modules.Books.Dtos;

public record CreateBookRequest(
    [Required]
    [StringLength(200, MinimumLength = 1)]
    string Title,

    [Required]
    [StringLength(150, MinimumLength = 1)]
    string Author,

    [StringLength(150, MinimumLength = 1)]
    string? Publisher,

    [StringLength(2000, MinimumLength = 1)]
    string? Description,

    string? Isbn,

    [EnumDataType(typeof(BookCategory))]
    BookCategory Category,

    [Range(1, 10000)]
    int TotalCopies
);