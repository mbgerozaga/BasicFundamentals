using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BasicEcommerce.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RenameProductImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Url",
                table: "ProductImages",
                newName: "Filename");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Filename",
                table: "ProductImages",
                newName: "Url");
        }
    }
}
