using Library.Api.Common;
using Library.Api.Common.Exceptions;
using Library.Api.Common.Utils;
using Library.Api.Modules.Books.Domain.Enum;

namespace Library.Api.Modules.Books.Domain;

public class Book : BaseEntity
{
    public string Title { get; private set; }
    public string Author { get; private set; }
    public string? Publisher { get; private set; }
    public string? Description { get; private set; }
    public string? Isbn { get; private set; }
    public BookCategory Category { get; private set; }
    public int TotalCopies { get; private set; }
    
    public bool IsActive { get; private set; }
    
    public long Version { get; private set; }

    private Book(
        string title,
        string author,
        string? publisher,
        string? description,
        string? isbn,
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
        string? publisher,
        string? description,
        string? isbn,
        BookCategory category,
        int totalCopies)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required");

        if (string.IsNullOrWhiteSpace(author))
            throw new DomainException("Author is required");

        if (!System.Enum.IsDefined(category))
            throw new DomainException("Category is required");

        if (totalCopies < 0)
        {
            throw new DomainException("Total Copies cannot be negative");
        }
        
        return new Book(
            TextNormalizer.NormalizeRequiredText(title),
            TextNormalizer.NormalizeRequiredText(author),
            TextNormalizer.NormalizeOptionalText(publisher),
            TextNormalizer.NormalizeOptionalText(description),
            TextNormalizer.NormalizeIsbn(isbn), 
            category,
            totalCopies);
    }
    
    public void UpdateBookDetails(
        Optional<string?> title,
        Optional<string?> author,
        Optional<string?> publisher,
        Optional<string?> description,
        Optional<string?> isbn,
        Optional<BookCategory?> category)
    {
        if (!IsActive)
            throw new DomainException("Cannot update an inactive book.");

        if (title.IsSpecified)
        {
            if (string.IsNullOrWhiteSpace(title.Value))
                throw new DomainException("Title is required");

            Title = TextNormalizer.NormalizeRequiredText(title.Value);
        }

        if (author.IsSpecified)
        {
            if (string.IsNullOrWhiteSpace(author.Value))
                throw new DomainException("Author is required");

            Author = TextNormalizer.NormalizeRequiredText(author.Value);
        }

        if (publisher.IsSpecified)
            Publisher = TextNormalizer.NormalizeOptionalText(publisher.Value);

        if (description.IsSpecified)
            Description = TextNormalizer.NormalizeOptionalText(description.Value);

        if (isbn.IsSpecified)
            Isbn = TextNormalizer.NormalizeIsbn(isbn.Value);

        if (!category.IsSpecified) return;

        var categoryValue = category.Value;
        if (categoryValue is null ||
            !System.Enum.IsDefined(categoryValue.Value))
            throw new DomainException("Category is invalid");

        Category = categoryValue.Value;
    }
    
    public void ChangeTotalCopies(int totalCopies)
    {
        if (!IsActive)
            throw new DomainException("Cannot update an inactive book.");

        if (totalCopies < 0)
            throw new DomainException("Total copies cannot be negative");

        TotalCopies = totalCopies;
    }

    internal void IncrementVersion()
    {
        Version++;
    }
}