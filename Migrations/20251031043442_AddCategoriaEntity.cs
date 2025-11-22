using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventarioApp.Migrations
{
   
    public partial class AddCategoriaEntity : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "idCategoria",
                table: "producto",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "categoria",
                columns: table => new
                {
                    idCategoria = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    nombre = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categoria", x => x.idCategoria);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_producto_idCategoria",
                table: "producto",
                column: "idCategoria");

            migrationBuilder.AddForeignKey(
                name: "FK_producto_categoria_idCategoria",
                table: "producto",
                column: "idCategoria",
                principalTable: "categoria",
                principalColumn: "idCategoria",
                onDelete: ReferentialAction.Cascade);
        }

       
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_producto_categoria_idCategoria",
                table: "producto");

            migrationBuilder.DropTable(
                name: "categoria");

            migrationBuilder.DropIndex(
                name: "IX_producto_idCategoria",
                table: "producto");

            migrationBuilder.DropColumn(
                name: "idCategoria",
                table: "producto");
        }
    }
}
