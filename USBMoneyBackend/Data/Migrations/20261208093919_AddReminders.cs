using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USBMoneyBackend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReminders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reminders",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Frequency = table.Column<int>(type: "int", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    SortOrder = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reminders", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reminders_UpdatedAt_Deleted",
                table: "Reminders",
                columns: new[] { "UpdatedAt", "Deleted" });

            migrationBuilder.Sql("""
                CREATE OR ALTER TRIGGER [dbo].[Reminders_datasync] ON [dbo].[Reminders] AFTER INSERT, UPDATE AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE [dbo].[Reminders] SET [UpdatedAt] = SYSUTCDATETIME() WHERE [Id] IN (SELECT [Id] FROM INSERTED);
                END
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reminders");
        }
    }
}
