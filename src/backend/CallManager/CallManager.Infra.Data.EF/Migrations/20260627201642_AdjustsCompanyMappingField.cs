using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CallManager.Infra.Data.EF.Migrations
{
    /// <inheritdoc />
    public partial class AdjustsCompanyMappingField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SocialReason",
                table: "Company",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte>(
                name: "ClientType",
                table: "Company",
                type: "tinyint unsigned",
                nullable: false,
                defaultValueSql: "0",
                oldClrType: typeof(byte),
                oldType: "tinyint unsigned");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Company",
                keyColumn: "SocialReason",
                keyValue: null,
                column: "SocialReason",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "SocialReason",
                table: "Company",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<byte>(
                name: "ClientType",
                table: "Company",
                type: "tinyint unsigned",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint unsigned",
                oldDefaultValueSql: "0");
        }
    }
}
