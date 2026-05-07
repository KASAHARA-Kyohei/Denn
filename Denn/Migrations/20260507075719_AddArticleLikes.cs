using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Denn.Migrations
{
    /// <inheritdoc />
    public partial class AddArticleLikes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (migrationBuilder.ActiveProvider == "Npgsql.EntityFrameworkCore.PostgreSQL")
            {
                migrationBuilder.CreateTable(
                    name: "ArticleLikes",
                    columns: table => new
                    {
                        Id = table.Column<int>(type: "integer", nullable: false)
                            .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                        ArticleId = table.Column<int>(type: "integer", nullable: false),
                        UserAccount = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                        CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_ArticleLikes", x => x.Id);
                        table.ForeignKey(
                            name: "FK_ArticleLikes_Articles_ArticleId",
                            column: x => x.ArticleId,
                            principalTable: "Articles",
                            principalColumn: "Id",
                            onDelete: ReferentialAction.Cascade);
                    });
            }
            else
            {
                migrationBuilder.CreateTable(
                    name: "ArticleLikes",
                    columns: table => new
                    {
                        Id = table.Column<int>(type: "int", nullable: false)
                            .Annotation("SqlServer:Identity", "1, 1"),
                        ArticleId = table.Column<int>(type: "int", nullable: false),
                        UserAccount = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                        CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_ArticleLikes", x => x.Id);
                        table.ForeignKey(
                            name: "FK_ArticleLikes_Articles_ArticleId",
                            column: x => x.ArticleId,
                            principalTable: "Articles",
                            principalColumn: "Id",
                            onDelete: ReferentialAction.Cascade);
                    });
            }

            migrationBuilder.CreateIndex(
                name: "IX_ArticleLikes_ArticleId",
                table: "ArticleLikes",
                column: "ArticleId");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleLikes_ArticleId_UserAccount",
                table: "ArticleLikes",
                columns: new[] { "ArticleId", "UserAccount" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArticleLikes");
        }
    }
}
