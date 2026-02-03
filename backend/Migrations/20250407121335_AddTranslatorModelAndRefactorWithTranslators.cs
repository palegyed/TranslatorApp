using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddTranslatorModelAndRefactorWithTranslators : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Source",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "Reference",
                table: "Analyses");

            migrationBuilder.DropColumn(
                name: "Source",
                table: "Analyses");

            migrationBuilder.AddColumn<int>(
                name: "TranslatorId",
                table: "Feedbacks",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReferenceTranslatorId",
                table: "Analyses",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SourceTranslatorId",
                table: "Analyses",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Translators",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Translators", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Translators",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "ChatGpt" },
                    { 2, "Google Translate" },
                    { 3, "DeepL" },
                    { 4, "Microsoft Translator" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Feedbacks_TranslatorId",
                table: "Feedbacks",
                column: "TranslatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Analyses_ReferenceTranslatorId",
                table: "Analyses",
                column: "ReferenceTranslatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Analyses_SourceTranslatorId",
                table: "Analyses",
                column: "SourceTranslatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Analyses_Translators_ReferenceTranslatorId",
                table: "Analyses",
                column: "ReferenceTranslatorId",
                principalTable: "Translators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Analyses_Translators_SourceTranslatorId",
                table: "Analyses",
                column: "SourceTranslatorId",
                principalTable: "Translators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_Translators_TranslatorId",
                table: "Feedbacks",
                column: "TranslatorId",
                principalTable: "Translators",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Analyses_Translators_ReferenceTranslatorId",
                table: "Analyses");

            migrationBuilder.DropForeignKey(
                name: "FK_Analyses_Translators_SourceTranslatorId",
                table: "Analyses");

            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_Translators_TranslatorId",
                table: "Feedbacks");

            migrationBuilder.DropTable(
                name: "Translators");

            migrationBuilder.DropIndex(
                name: "IX_Feedbacks_TranslatorId",
                table: "Feedbacks");

            migrationBuilder.DropIndex(
                name: "IX_Analyses_ReferenceTranslatorId",
                table: "Analyses");

            migrationBuilder.DropIndex(
                name: "IX_Analyses_SourceTranslatorId",
                table: "Analyses");

            migrationBuilder.DropColumn(
                name: "TranslatorId",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "ReferenceTranslatorId",
                table: "Analyses");

            migrationBuilder.DropColumn(
                name: "SourceTranslatorId",
                table: "Analyses");

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "Feedbacks",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Reference",
                table: "Analyses",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Source",
                table: "Analyses",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
