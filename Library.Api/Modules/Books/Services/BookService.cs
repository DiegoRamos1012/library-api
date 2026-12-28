using Library.Api.Common.Exceptions;
using Library.Api.Common.Results;
using Library.Api.Common.Utils;
using Library.Api.Modules.Books.Domain;
using Library.Api.Modules.Books.Dtos;
using Library.Api.Modules.Books.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Modules.Books.Services;

public class BookService(IBookRepository bookRepository)
{
    public async Task<Result<Book>> CreateAsync(CreateBookRequest request, CancellationToken cancellationToken)
    {
        var isbn = TextNormalizer.NormalizeIsbn(request.Isbn);

        if (isbn is not null &&
            await bookRepository.ExistsByIsbnAsync(isbn, cancellationToken))
        {
            return Result<Book>.Failure(BookErrors.IsbnAlreadyExists);
        }

        Book newBook;

        try
        {
            newBook = Book.Create(
                title: request.Title,
                author: request.Author,
                publisher: request.Publisher,
                description: request.Description,
                isbn: request.Isbn,
                category: request.Category,
                totalCopies: request.TotalCopies
            );
        }
        catch (DomainException ex)
        {
            return Result<Book>.Failure("BOOK_INVALID_INPUT", ex.Message);
        }

        await bookRepository.AddAsync(newBook, cancellationToken);

        return Result<Book>.Success(newBook);
    }

    public async Task<Result<Book>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var fetchedBook = await bookRepository.GetByIdAsync(id, cancellationToken);

        return fetchedBook is null ? Result<Book>.Failure(BookErrors.NotFound) : Result<Book>.Success(fetchedBook);
    }
    
    public async Task<Result<Book>> GetByIsbnAsync(string isbn, CancellationToken cancellationToken)
    {
        var fetchedBook = await bookRepository.GetByIsbnAsync(isbn, cancellationToken);

        return fetchedBook is null ? Result<Book>.Failure(BookErrors.NotFound) : Result<Book>.Success(fetchedBook);
    }

    public async Task<Result<IReadOnlyList<Book>>> GetAllAsync(
        int page, 
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var books = await bookRepository.GetAllAsync(page, pageSize, cancellationToken);

        return Result<IReadOnlyList<Book>>.Success(books);
    }

    public async Task<Result<Book>> UpdateAsync(
        Guid id,
        UpdateBookRequest request,
        CancellationToken cancellationToken = default)
    {
        var fetchedBook = await bookRepository.GetByIdAsync(id, cancellationToken);

        if (fetchedBook is null)
            return Result<Book>.Failure(BookErrors.NotFound);

        var isbn = request.Isbn;

        if (request.Isbn.IsSpecified)
        {
            var normalizedIsbn = TextNormalizer.NormalizeIsbn(request.Isbn.Value);

            if (normalizedIsbn is not null &&
                normalizedIsbn != fetchedBook.Isbn &&
                await bookRepository.ExistsByIsbnAsync(normalizedIsbn, cancellationToken))
            {
                return Result<Book>.Failure(BookErrors.IsbnAlreadyExists);
            }

            isbn = new Optional<string?>(true, normalizedIsbn);
        }

        try
        {
            fetchedBook.UpdateBookDetails(
                title: request.Title,
                author: request.Author,
                publisher: request.Publisher,
                description: request.Description,
                isbn: isbn,
                category: request.Category);
        }
        catch (DomainException ex)
        {
            return Result<Book>.Failure("BOOK_INVALID_INPUT", ex.Message);
        }

        try
        {
            await bookRepository.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<Book>.Failure(BookErrors.ConcurrencyConflict);
        }

        return Result<Book>.Success(fetchedBook);
    }
}