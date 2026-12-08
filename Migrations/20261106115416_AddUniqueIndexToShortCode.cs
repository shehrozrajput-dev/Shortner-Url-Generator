using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Url_Shortner.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexToShortCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ShortCode",
                table: "ShorterUrl",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_ShorterUrl_ShortCode",
                table: "ShorterUrl",
                column: "ShortCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ShorterUrl_ShortCode",
                table: "ShorterUrl");

            migrationBuilder.AlterColumn<string>(
                name: "ShortCode",
                table: "ShorterUrl",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
