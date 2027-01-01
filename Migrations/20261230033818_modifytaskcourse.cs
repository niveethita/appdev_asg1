using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ad_asg1_niveethita.Migrations;

/// <inheritdoc />
public partial class _20261230033818_modifytaskcourse : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Task_Course_courseid",
            table: "Task");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Task",
            table: "Task");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Course",
            table: "Course");

        migrationBuilder.AlterColumn<Guid>(
            name: "courseid",
            table: "Task",
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(10)",
            oldMaxLength: 10);

        migrationBuilder.AlterColumn<Guid>(
            name: "id",
            table: "Task",
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(10)",
            oldMaxLength: 10);

        migrationBuilder.AlterColumn<Guid>(
            name: "id",
            table: "Course",
            type: "uniqueidentifier",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(10)",
            oldMaxLength: 10);

        migrationBuilder.AddPrimaryKey(
            name: "PK_Task",
            table: "Task",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Course",
            table: "Course",
            column: "id");

        migrationBuilder.AddForeignKey(
            name: "FK_Task_Course_courseid",
            table: "Task",
            column: "courseid",
            principalTable: "Course",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Task_Course_courseid",
            table: "Task");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Task",
            table: "Task");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Course",
            table: "Course");

        migrationBuilder.AlterColumn<string>(
            name: "courseid",
            table: "Task",
            type: "nvarchar(10)",
            maxLength: 10,
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AlterColumn<string>(
            name: "id",
            table: "Task",
            type: "nvarchar(10)",
            maxLength: 10,
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AlterColumn<string>(
            name: "id",
            table: "Course",
            type: "nvarchar(10)",
            maxLength: 10,
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uniqueidentifier");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Task",
            table: "Task",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Course",
            table: "Course",
            column: "id");

        migrationBuilder.AddForeignKey(
            name: "FK_Task_Course_courseid",
            table: "Task",
            column: "courseid",
            principalTable: "Course",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }
}