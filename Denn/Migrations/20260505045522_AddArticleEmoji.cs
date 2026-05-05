using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Denn.Migrations
{
    /// <inheritdoc />
    public partial class AddArticleEmoji : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Emoji",
                table: "Articles",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "📝");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Emoji",
                table: "Articles");
        }
    }
}
