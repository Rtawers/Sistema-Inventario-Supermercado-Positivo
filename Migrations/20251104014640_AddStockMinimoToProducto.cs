using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventarioApp.Migrations
{
    /// <inheritdoc />
    public partial class AddStockMinimoToProducto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "stockMinimo",
                table: "producto",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "stockMinimo",
                table: "producto");
        }
    }
}
