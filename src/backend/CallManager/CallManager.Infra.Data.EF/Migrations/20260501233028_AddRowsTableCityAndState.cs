using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CallManager.Infra.Data.EF.Migrations
{
    /// <inheritdoc />
    public partial class AddRowsTableCityAndState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var StatsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Seed\\Stats", "Insert_Stats.sql");
            var fileStats = File.ReadAllText(StatsPath);
            migrationBuilder.Sql(fileStats);

            var Cities = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Seed\\Cities", "Insert_Cityes.sql");
            var fileCities = File.ReadAllText(Cities);
            migrationBuilder.Sql(fileCities);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var StatsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Seed\\Stats", "Del_Stats.sql");
            var fileStats = File.ReadAllText(StatsPath);
            migrationBuilder.Sql(fileStats);

            var CityPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Seed\\Cities", "Del_Cityes.sql");
            var fileCity = File.ReadAllText(CityPath);
            migrationBuilder.Sql(fileCity);
        }
    }
}