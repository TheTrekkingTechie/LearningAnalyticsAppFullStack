using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LearningAnalyticsApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ModuleLecturer",
                table: "ModuleLecturer");

            migrationBuilder.RenameTable(
                name: "ModuleLecturer",
                newName: "ModuleLecturers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ModuleLecturers",
                table: "ModuleLecturers",
                columns: new[] { "ModuleID", "LecturerId" });

            migrationBuilder.CreateTable(
                name: "StudentModules",
                columns: table => new
                {
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    ModuleID = table.Column<int>(type: "int", nullable: false),
                    AcademicYear = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentModules", x => new { x.StudentID, x.ModuleID });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentModules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ModuleLecturers",
                table: "ModuleLecturers");

            migrationBuilder.RenameTable(
                name: "ModuleLecturers",
                newName: "ModuleLecturer");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ModuleLecturer",
                table: "ModuleLecturer",
                columns: new[] { "ModuleID", "LecturerId" });
        }
    }
}
