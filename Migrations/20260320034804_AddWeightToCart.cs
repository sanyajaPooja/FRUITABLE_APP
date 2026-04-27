using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fruitable_app.Migrations
{
    /// <inheritdoc />
    public partial class AddWeightToCart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SelectedWeight",
                table: "Cart",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelectedWeight",
                table: "Cart");
        }
    }
}
