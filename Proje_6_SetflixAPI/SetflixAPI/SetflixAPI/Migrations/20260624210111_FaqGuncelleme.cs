using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SetflixAPI.Migrations
{
    /// <inheritdoc />
    public partial class FaqGuncelleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "FAQs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "FAQs",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
