using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiblioCitation.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDomainRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BibliographyCollections_AspNetUsers_UserId",
                table: "BibliographyCollections");

            migrationBuilder.DropForeignKey(
                name: "FK_Publications_AspNetUsers_UserId",
                table: "Publications");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Citations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PublicationBibliographyCollections",
                columns: table => new
                {
                    BibliographyCollectionsId = table.Column<int>(type: "int", nullable: false),
                    PublicationsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicationBibliographyCollections", x => new { x.BibliographyCollectionsId, x.PublicationsId });
                    table.ForeignKey(
                        name: "FK_PublicationBibliographyCollections_BibliographyCollections_BibliographyCollectionsId",
                        column: x => x.BibliographyCollectionsId,
                        principalTable: "BibliographyCollections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PublicationBibliographyCollections_Publications_PublicationsId",
                        column: x => x.PublicationsId,
                        principalTable: "Publications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PublicationTags",
                columns: table => new
                {
                    PublicationsId = table.Column<int>(type: "int", nullable: false),
                    TagsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicationTags", x => new { x.PublicationsId, x.TagsId });
                    table.ForeignKey(
                        name: "FK_PublicationTags_Publications_PublicationsId",
                        column: x => x.PublicationsId,
                        principalTable: "Publications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PublicationTags_Tags_TagsId",
                        column: x => x.TagsId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Citations_UserId",
                table: "Citations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PublicationBibliographyCollections_PublicationsId",
                table: "PublicationBibliographyCollections",
                column: "PublicationsId");

            migrationBuilder.CreateIndex(
                name: "IX_PublicationTags_TagsId",
                table: "PublicationTags",
                column: "TagsId");

            migrationBuilder.AddForeignKey(
                name: "FK_BibliographyCollections_AspNetUsers_UserId",
                table: "BibliographyCollections",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Citations_AspNetUsers_UserId",
                table: "Citations",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Publications_AspNetUsers_UserId",
                table: "Publications",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BibliographyCollections_AspNetUsers_UserId",
                table: "BibliographyCollections");

            migrationBuilder.DropForeignKey(
                name: "FK_Citations_AspNetUsers_UserId",
                table: "Citations");

            migrationBuilder.DropForeignKey(
                name: "FK_Publications_AspNetUsers_UserId",
                table: "Publications");

            migrationBuilder.DropTable(
                name: "PublicationBibliographyCollections");

            migrationBuilder.DropTable(
                name: "PublicationTags");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropIndex(
                name: "IX_Citations_UserId",
                table: "Citations");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Citations");

            migrationBuilder.AddForeignKey(
                name: "FK_BibliographyCollections_AspNetUsers_UserId",
                table: "BibliographyCollections",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Publications_AspNetUsers_UserId",
                table: "Publications",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
