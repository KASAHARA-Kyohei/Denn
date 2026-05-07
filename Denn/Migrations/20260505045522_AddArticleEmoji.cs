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
            if (migrationBuilder.ActiveProvider == "Npgsql.EntityFrameworkCore.PostgreSQL")
            {
                migrationBuilder.AddColumn<string>(
                    name: "Emoji",
                    table: "Articles",
                    type: "character varying(16)",
                    maxLength: 16,
                    nullable: false,
                    defaultValue: "📝");
            }
            else
            {
                migrationBuilder.AddColumn<string>(
                    name: "Emoji",
                    table: "Articles",
                    type: "nvarchar(16)",
                    maxLength: 16,
                    nullable: false,
                    defaultValue: "📝");
            }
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
