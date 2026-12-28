using Library.Api.Common.Results;

namespace Library.Api.Modules.Books;

public static class BookErrors
{
    public static readonly ResultError IsbnAlreadyExists =
        new("BOOK_ISBN_ALREADY_EXISTS", "Isbn already exists");
    
    public static readonly ResultError NotFound =
        new("BOOK_NOT_FOUND", "Book not found");
}