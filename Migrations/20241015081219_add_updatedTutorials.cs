using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace A2Website.Migrations
{
    /// <inheritdoc />
    public partial class add_updatedTutorials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Tutorials",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Tutorials");
        }
    }
}
