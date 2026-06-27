using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CallManager.Infra.Data.EF.Migrations
{
    /// <inheritdoc />
    public partial class AddForIndividualsAndLegalEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "ClientType",
                table: "Company",
                type: "tinyint unsigned",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "Cpf",
                table: "Company",
                type: "varchar(14)",
                maxLength: 14,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "StateRegistration",
                table: "Company",
                type: "varchar(20)",
                maxLength: 20,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientType",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "Cpf",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "StateRegistration",
                table: "Company");
        }
    }
}
