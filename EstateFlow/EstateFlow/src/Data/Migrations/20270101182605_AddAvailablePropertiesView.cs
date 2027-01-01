using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EstateFlow.src.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAvailablePropertiesView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        CREATE OR ALTER VIEW vw_AvailableProperties AS
        SELECT
            p.Id,
            p.PropertyType,
            p.Name,
            p.Address,
            p.TotalCost,
            p.AmountSpent,
            (p.TotalCost - p.AmountSpent) AS Remaining,
            d.Name AS DeveloperName,
            u.FullName AS OwnerName,
            p.Status
        FROM Properties p
        INNER JOIN Developers d ON p.DeveloperId = d.Id
        LEFT JOIN Users u ON p.OwnerId = u.UserId
        WHERE p.IsDeleted = 0 AND p.Status = 'Available';
    ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS vw_AvailableProperties;");
        }
    }
}
