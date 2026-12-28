using Library.Api.Data;
using Library.Api.Modules.Books.Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using BookEntity = Library.Api.Modules.Books.Domain.Book;

namespace Library.Api.Tests.Modules.Book.Data;

public class BookConfigurationTests
{
    [Fact]
    public void Category_UsesEnumNameAsStringProviderValue()
    {
        using var context = CreateContext();
        var property = context.Model.FindEntityType(typeof(BookEntity))!
            .FindProperty(nameof(BookEntity.Category))!;
        var converter = property.GetTypeMapping().Converter;

        Assert.NotNull(converter);
        Assert.Equal(typeof(string), converter.ProviderClrType);
        Assert.Equal("ScienceFiction", converter.ConvertToProvider(BookCategory.ScienceFiction));
        Assert.Equal(BookCategory.ScienceFiction, converter.ConvertFromProvider("ScienceFiction"));
        Assert.Equal(20, property.GetMaxLength());
    }

    [Fact]
    public void Configure_SetsBookTableAndDatabaseConstraints()
    {
        using var context = CreateContext();
        var entityType = context.GetService<IDesignTimeModel>().Model.FindEntityType(typeof(BookEntity))!;

        Assert.Equal("books", entityType.GetTableName());
        Assert.Contains(entityType.GetIndexes(), index =>
            index.IsUnique && index.Properties.Count == 1 && index.Properties[0].Name == nameof(BookEntity.Isbn));
        Assert.True(entityType.FindProperty(nameof(BookEntity.Version))!.IsConcurrencyToken);
        Assert.Contains(entityType.GetCheckConstraints(), constraint =>
            constraint.Name == "CK_Books_TotalCopies_NonNegative");
    }

    [Theory]
    [InlineData(nameof(BookEntity.Title), 200)]
    [InlineData(nameof(BookEntity.Author), 150)]
    [InlineData(nameof(BookEntity.Publisher), 150)]
    [InlineData(nameof(BookEntity.Description), 2000)]
    [InlineData(nameof(BookEntity.Isbn), 13)]
    public void Configure_SetsTextPropertyMaximumLength(string propertyName, int expectedLength)
    {
        using var context = CreateContext();
        var property = context.Model.FindEntityType(typeof(BookEntity))!.FindProperty(propertyName)!;

        Assert.Equal(expectedLength, property.GetMaxLength());
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=LibraryApiTests;Username=test;Password=test")
            .Options;

        return new AppDbContext(options, TimeProvider.System);
    }
}





