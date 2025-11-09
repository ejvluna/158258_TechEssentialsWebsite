using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace A2Website.Migrations
{
    /// <inheritdoc />
    public partial class AddImagePathToTechBasics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "TechBasics",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "TechBasics");
        }
    }
}
