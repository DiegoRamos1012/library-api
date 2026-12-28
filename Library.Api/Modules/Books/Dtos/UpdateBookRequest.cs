using Library.Api.Common.Utils;
using Library.Api.Modules.Books.Domain.Enums;

namespace Library.Api.Modules.Books.Dtos;

public record UpdateBookRequest
{
    [OptionalStringLength(200)]
    public Optional<string?> Title { get; init; }

    [OptionalStringLength(150)]
    public Optional<string?> Author { get; init; }

    [OptionalStringLength(150)]
    public Optional<string?> Publisher { get; init; }

    [OptionalStringLength(2000)]
    public Optional<string?> Description { get; init; }

    public Optional<string?> Isbn { get; init; }
    public Optional<BookCategory?> Category { get; init; }
}