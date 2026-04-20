using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebAppVeterinaria.Migrations
{
    /// <inheritdoc />
    public partial class inicial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mascotas_Especies_EspecieId",
                table: "Mascotas");

            migrationBuilder.AlterColumn<int>(
                name: "EspecieId",
                table: "Mascotas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Mascotas_Especies_EspecieId",
                table: "Mascotas",
                column: "EspecieId",
                principalTable: "Especies",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mascotas_Especies_EspecieId",
                table: "Mascotas");

            migrationBuilder.AlterColumn<int>(
                name: "EspecieId",
                table: "Mascotas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Mascotas_Especies_EspecieId",
                table: "Mascotas",
                column: "EspecieId",
                principalTable: "Especies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
