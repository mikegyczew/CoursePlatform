using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AllowVocabularyDuplicatesAcrossCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VocabularyItems_UserId_Word",
                table: "VocabularyItems");

            migrationBuilder.CreateIndex(
                name: "IX_VocabularyItems_UserId_Word",
                table: "VocabularyItems",
                columns: new[] { "UserId", "Word" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VocabularyItems_UserId_Word",
                table: "VocabularyItems");

            migrationBuilder.CreateIndex(
                name: "IX_VocabularyItems_UserId_Word",
                table: "VocabularyItems",
                columns: new[] { "UserId", "Word" },
                unique: true);
        }
    }
}
