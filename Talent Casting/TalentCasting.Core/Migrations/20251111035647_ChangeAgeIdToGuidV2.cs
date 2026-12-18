using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TalentCasting.Core.Migrations
{
    /// <inheritdoc />
    public partial class ChangeAgeIdToGuidV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "agen_id",
                table: "Mst_AgeCategory",
                newName: "age_id");

            migrationBuilder.AlterColumn<Guid>(
                name: "updated_by",
                table: "Mst_AgeCategory",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "deleted_by",
                table: "Mst_AgeCategory",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "created_by",
                table: "Mst_AgeCategory",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "age_id",
                table: "Mst_AgeCategory",
                newName: "agen_id");

            migrationBuilder.AlterColumn<int>(
                name: "updated_by",
                table: "Mst_AgeCategory",
                type: "int",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "deleted_by",
                table: "Mst_AgeCategory",
                type: "int",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "created_by",
                table: "Mst_AgeCategory",
                type: "int",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);
        }
    }
}
