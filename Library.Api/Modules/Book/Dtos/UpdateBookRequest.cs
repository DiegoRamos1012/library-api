using Library.Api.Common.Utils;

namespace Library.Api.Modules.Book.Dtos;

public record UpdateBookRequest
{
    public Optional<string?> Title { get; init; }
    public Optional<string?> Author { get; init; }
    public Optional<string?> Publisher { get; init; }
    public Optional<string?> Description { get; init; }
    public Optional<string?> Isbn { get; init; }
    public Optional<BookCategory?> Category { get; init; }
}