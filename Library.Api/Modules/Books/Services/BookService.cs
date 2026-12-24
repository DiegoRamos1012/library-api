using Library.Api.Common.Exceptions;
using Library.Api.Common.Results;
using Library.Api.Common.Utils;
using Library.Api.Modules.Books.Domain;
using Library.Api.Modules.Books.Dtos;
using Library.Api.Modules.Books.Repositories;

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
}