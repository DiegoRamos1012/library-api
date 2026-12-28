using Library.Api.Modules.Books.Domain;

namespace Library.Api.Modules.Books.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsByIsbnAsync(string isbn, CancellationToken cancellationToken);

    Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken);

    Task<IReadOnlyList<Book>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);

    Task AddAsync(Book book, CancellationToken cancellationToken);

    Task SaveChangesAsync();
}