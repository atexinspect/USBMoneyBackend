using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace USBMoneyBackend.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDirectDebitTerm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Term",
                table: "DirectDebits",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Term",
                table: "DirectDebits");
        }
    }
}
