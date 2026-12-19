using Library.Api.Modules.Books.Domain;

namespace Library.Api.Modules.Books.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(Guid id);
}