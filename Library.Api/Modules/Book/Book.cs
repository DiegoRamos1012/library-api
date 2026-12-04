using Library.Api.Common;
using Library.Api.Common.Exceptions;

namespace Library.Api.Modules.Book;

public class Book : BaseEntity
{
    public string Title { get; private set; }
    public string Author { get; private set; }
    public string Publisher { get; private set; }
    public string Description { get; private set; }
    public string Isbn { get; private set; }
    public BookCategory Category { get; private set; }
    public int TotalCopies { get; private set; }
    
    public bool IsActive { get; private set; }
    
    public long Version { get; private set; }

    private Book(
        string title,
        string author,
        string publisher,
        string description,
        string isbn,
        BookCategory category,
        int totalCopies)
    {
        Title = title;
        Author = author;
        Publisher = publisher;
        Description = description;
        Isbn = isbn;
        Category = category;
        TotalCopies = totalCopies;
        IsActive = true;
    }
    
    public static Book Create(
        string title,
        string author,
        string publisher,
        string description,
        string isbn,
        BookCategory category,
        int totalCopies)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required");

        if (string.IsNullOrWhiteSpace(author))
            throw new DomainException("Author is required");

        if (string.IsNullOrWhiteSpace(category.ToString()))
            throw new DomainException("Category is required");
        
        return new Book(
            title,
            author,
            publisher,
            description,
            isbn,
            category,
            totalCopies);
    }
    
    public void UpdateDetails(
        string title,
        string author,
        string publisher,
        string description,
        string isbn,
        BookCategory category)
    {
        if (!IsActive)
            throw new DomainException("Cannot update an inactive book.");

        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required");

        if (string.IsNullOrWhiteSpace(author))
            throw new DomainException("Author is required");

        Title = title;
        Author = author;
        Publisher = publisher;
        Description = description;
        Isbn = isbn;
        Category = category;
    }

    public void ChangeTotalCopies(int totalCopies)
    {
        if (totalCopies < 0)
        {
            throw new DomainException("Total copies cannot be negative");
        }

        TotalCopies = totalCopies;
    }

    internal void IncrementVersion()
    {
        Version++;
    }
}