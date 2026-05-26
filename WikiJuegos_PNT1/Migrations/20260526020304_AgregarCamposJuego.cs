using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WikiJuegos_PNT1.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCamposJuego : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagenUrl",
                table: "Juegos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "Juegos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagenUrl",
                table: "Juegos");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Juegos");
        }
    }
}
