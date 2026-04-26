using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LearningAnalyticsApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddModuleLecturer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ModuleLecturer",
                columns: table => new
                {
                    ModuleID = table.Column<int>(type: "int", nullable: false),
                    LecturerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModuleLecturer", x => new { x.ModuleID, x.LecturerId });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ModuleLecturer");
        }
    }
}
