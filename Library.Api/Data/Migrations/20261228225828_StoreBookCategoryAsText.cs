using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class StoreBookCategoryAsText : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "books"
                ALTER COLUMN "Category" TYPE character varying(20)
                USING CASE "Category"
                    WHEN 0 THEN 'Fiction'
                    WHEN 1 THEN 'Fantasy'
                    WHEN 2 THEN 'ScienceFiction'
                    WHEN 3 THEN 'Romance'
                    WHEN 4 THEN 'Mystery'
                    WHEN 5 THEN 'Thriller'
                    WHEN 6 THEN 'Horror'
                    WHEN 7 THEN 'Adventure'
                    WHEN 8 THEN 'Biography'
                    WHEN 9 THEN 'History'
                    WHEN 10 THEN 'Philosophy'
                    WHEN 11 THEN 'Psychology'
                    WHEN 12 THEN 'Science'
                    WHEN 13 THEN 'Technology'
                    WHEN 14 THEN 'Education'
                    WHEN 15 THEN 'Religion'
                    WHEN 16 THEN 'Poetry'
                    WHEN 17 THEN 'Drama'
                    WHEN 18 THEN 'Comics'
                    WHEN 19 THEN 'Manga'
                    WHEN 20 THEN 'SelfHelp'
                    WHEN 21 THEN 'Children'
                    WHEN 22 THEN 'Other'
                    ELSE NULL
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "books"
                ALTER COLUMN "Category" TYPE integer
                USING CASE "Category"
                    WHEN 'Fiction' THEN 0
                    WHEN 'Fantasy' THEN 1
                    WHEN 'ScienceFiction' THEN 2
                    WHEN 'Romance' THEN 3
                    WHEN 'Mystery' THEN 4
                    WHEN 'Thriller' THEN 5
                    WHEN 'Horror' THEN 6
                    WHEN 'Adventure' THEN 7
                    WHEN 'Biography' THEN 8
                    WHEN 'History' THEN 9
                    WHEN 'Philosophy' THEN 10
                    WHEN 'Psychology' THEN 11
                    WHEN 'Science' THEN 12
                    WHEN 'Technology' THEN 13
                    WHEN 'Education' THEN 14
                    WHEN 'Religion' THEN 15
                    WHEN 'Poetry' THEN 16
                    WHEN 'Drama' THEN 17
                    WHEN 'Comics' THEN 18
                    WHEN 'Manga' THEN 19
                    WHEN 'SelfHelp' THEN 20
                    WHEN 'Children' THEN 21
                    WHEN 'Other' THEN 22
                    ELSE NULL
                END;
                """);
        }
    }
}
