using Library.Api.Data;
using Library.Api.Modules.Books.Domain;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Modules.Books.Repositories;

public class BookRepository(AppDbContext ctx) : IBookRepository
{
    public async Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await ctx.Books.FirstOrDefaultAsync(b => b.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<bool> ExistsByIsbnAsync(string isbn, CancellationToken cancellationToken)
    {
        return await ctx.Books.AnyAsync(b => b.Isbn == isbn, cancellationToken);
    }

    public async Task<Book?> GetByIsbnAsync(string isbn, CancellationToken cancellationToken)
    {
        return await ctx.Books.FirstOrDefaultAsync(b => b.Isbn == isbn, cancellationToken);
    }

    public async Task<List<Book>> GetAllAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return await ctx.Books
            .AsNoTracking()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Book book, CancellationToken cancellationToken)
    {
        ctx.Books.Add(book);
        await ctx.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveChangesAsync()
    {
        await ctx.SaveChangesAsync();
    }
}