using Library.Api.Common.Utils;
using Library.Api.Modules.Books;
using Library.Api.Modules.Books.Domain.Enum;
using Library.Api.Modules.Books.Dtos;
using Library.Api.Modules.Books.Repositories;
using Library.Api.Modules.Books.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using BookEntity = Library.Api.Modules.Books.Domain.Book;

namespace Library.Api.Tests.Modules.Book.Service;

public class BookServiceTests
{
    [Fact]
    public async Task UpdateAsync_WhenSaveHasConcurrencyConflict_ReturnsConflictFailure()
    {
        var repository = new Mock<IBookRepository>();
        var book = BookEntity.Create(
            "Original title",
            "Author",
            null,
            null,
            null,
            BookCategory.Fiction,
            1);
        var bookId = book.Id;
        var request = new UpdateBookRequest
        {
            Title = new Optional<string?>(true, "Updated title")
        };

        repository
            .Setup(x => x.GetByIdAsync(bookId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(book);
        repository
            .Setup(x => x.SaveChangesAsync())
            .ThrowsAsync(new DbUpdateConcurrencyException());

        var service = new BookService(repository.Object);
        var result = await service.UpdateAsync(bookId, request);

        Assert.True(result.IsFailure);
        Assert.Equal(BookErrors.ConcurrencyConflict.Code, result.Error.Code);
        repository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}


