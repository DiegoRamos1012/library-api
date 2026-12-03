using Library.Api.Common;

namespace Library.Api.Modules.Book;

public class Book(string title, string author, BookCategory category, string isbn)
    : BaseEntity
{
    public string Title { get; private set; } = title;

    public string Author { get; private set; } = author;

    public BookCategory Category { get; private set; } = category;

    public string Isbn { get; private set; } = isbn;
}