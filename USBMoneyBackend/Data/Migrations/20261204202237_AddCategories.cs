using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USBMoneyBackend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    SortOrder = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_UpdatedAt_Deleted",
                table: "Categories",
                columns: new[] { "UpdatedAt", "Deleted" });

            migrationBuilder.Sql("""
                CREATE OR ALTER TRIGGER [dbo].[Categories_datasync] ON [dbo].[Categories] AFTER INSERT, UPDATE AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE [dbo].[Categories] SET [UpdatedAt] = SYSUTCDATETIME() WHERE [Id] IN (SELECT [Id] FROM INSERTED);
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
