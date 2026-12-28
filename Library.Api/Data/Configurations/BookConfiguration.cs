using Library.Api.Modules.Books.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Api.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("books", table =>
            table.HasCheckConstraint("CK_Books_TotalCopies_NonNegative", "\"TotalCopies\" >= 0"));

        builder.Property(book => book.Title).HasMaxLength(200).IsRequired();
        builder.Property(book => book.Author).HasMaxLength(150).IsRequired();
        builder.Property(book => book.Publisher).HasMaxLength(150);
        builder.Property(book => book.Description).HasMaxLength(2000);
        builder.Property(book => book.Isbn).HasMaxLength(13);
        builder.Property(book => book.Category).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(book => book.Isbn).IsUnique();

        builder.Property(book => book.Version)
            .IsConcurrencyToken();
    }
}