using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.model.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexToDescriptionName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE ""Transactions""
                SET ""DescriptionID"" = (
                    SELECT MIN(d2.""DescriptionID"")
                    FROM ""Descriptions"" d1
                    JOIN ""Descriptions"" d2 ON d1.""DescriptionName"" = d2.""DescriptionName"" COLLATE NOCASE
                    WHERE d1.""DescriptionID"" = ""Transactions"".""DescriptionID""
                )
                WHERE ""DescriptionID"" IN (
                    SELECT d.""DescriptionID""
                    FROM ""Descriptions"" d
                    WHERE d.""DescriptionID"" != (
                        SELECT MIN(d2.""DescriptionID"")
                        FROM ""Descriptions"" d2
                        WHERE d2.""DescriptionName"" = d.""DescriptionName"" COLLATE NOCASE
                    )
                );

                DELETE FROM ""Descriptions""
                WHERE ""DescriptionID"" NOT IN (
                    SELECT MIN(""DescriptionID"")
                    FROM ""Descriptions""
                    GROUP BY ""DescriptionName"" COLLATE NOCASE
                );

                CREATE UNIQUE INDEX IF NOT EXISTS ""IX_Descriptions_DescriptionName"" ON ""Descriptions"" (""DescriptionName"" COLLATE NOCASE);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS \"IX_Descriptions_DescriptionName\";");
        }
    }
}
