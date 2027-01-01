using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ad_asg1_niveethita.Migrations;

/// <inheritdoc />
public partial class _20261230092444_AddYearToCourse : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "year",
            table: "Course",
            type: "int",
            nullable: false,
            defaultValue: 0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "year",
            table: "Course");
    }
}
