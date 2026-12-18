using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TalentCasting.Core.Migrations
{
    /// <inheritdoc />
    public partial class ChangeAgeIdToGuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "age_id",
                table: "Mst_AgeCategory",
                newName: "agen_id");

            migrationBuilder.AlterColumn<Guid>(
                name: "age_id",
                table: "Mst_AgeCategory",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "age_id",
                table: "Mst_AgeCategory",
                newName: "age_id");

            migrationBuilder.AlterColumn<int>(
                name: "age_id",
                table: "Mst_AgeCategory",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier")
                .Annotation("SqlServer:Identity", "1, 1");
        }
    }
}
