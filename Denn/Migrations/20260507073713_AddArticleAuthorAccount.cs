using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Denn.Migrations
{
    /// <inheritdoc />
    public partial class AddArticleAuthorAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (migrationBuilder.ActiveProvider == "Npgsql.EntityFrameworkCore.PostgreSQL")
            {
                migrationBuilder.AddColumn<string>(
                    name: "AuthorAccount",
                    table: "Articles",
                    type: "character varying(256)",
                    maxLength: 256,
                    nullable: true);
            }
            else
            {
                migrationBuilder.AddColumn<string>(
                    name: "AuthorAccount",
                    table: "Articles",
                    type: "nvarchar(256)",
                    maxLength: 256,
                    nullable: true);
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AuthorAccount",
                table: "Articles");
        }
    }
}
