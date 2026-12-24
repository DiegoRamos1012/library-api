using Library.Api.Common.Results;

namespace Library.Api.Modules.Books;

public static class BookErrors
{
    public static readonly ResultError IsbnAlreadyExists =
        new("BOOK_ISBN_ALREADY_EXISTS", "Isbn Already Exists");
}