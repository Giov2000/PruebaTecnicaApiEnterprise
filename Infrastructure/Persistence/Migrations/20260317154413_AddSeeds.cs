using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Enterprises",
                columns: new[] { "Id", "Gln", "Name", "Nit" },
                values: new object[] { 1, 9876543210L, "Empresa Demo", 1234567890L });

            migrationBuilder.InsertData(
                table: "Codes",
                columns: new[] { "Id", "Description", "Name", "OwnerId" },
                values: new object[] { 1, "Codigo inicial", "Codigo 1", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Codes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Enterprises",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
