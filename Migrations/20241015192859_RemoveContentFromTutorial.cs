using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace A2Website.Migrations
{
    /// <inheritdoc />
    public partial class RemoveContentFromTutorial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Content",
                table: "Tutorials");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Content",
                table: "Tutorials",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
