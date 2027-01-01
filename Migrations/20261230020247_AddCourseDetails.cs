using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ad_asg1_niveethita.Migrations;

/// <inheritdoc />
public partial class _20261230020247_AddCourseDetails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "coursecode",
            table: "Course",
            type: "nvarchar(10)",
            maxLength: 10,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "description",
            table: "Course",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "semester",
            table: "Course",
            type: "int",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "coursecode",
            table: "Course");

        migrationBuilder.DropColumn(
            name: "description",
            table: "Course");

        migrationBuilder.DropColumn(
            name: "semester",
            table: "Course");
    }
}
