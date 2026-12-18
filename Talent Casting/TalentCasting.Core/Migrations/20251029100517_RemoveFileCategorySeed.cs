using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalentCasting.Core.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFileCategorySeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Mst_FileCategory",
                keyColumn: "category_id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Mst_FileCategory",
                keyColumn: "category_id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Mst_FileCategory",
                keyColumn: "category_id",
                keyValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Mst_FileCategory",
                columns: new[] { "category_id", "category_code", "category_name", "created_by", "created_date", "deleted_by", "deleted_date", "description", "is_active", "updated_by", "updated_date" },
                values: new object[,]
                {
                    { 1, "FC001", "Photo Casting", null, new DateTime(2025, 10, 29, 16, 57, 2, 131, DateTimeKind.Local).AddTicks(8021), null, null, "Foto talent untuk casting", true, null, null },
                    { 2, "FC002", "Video Casting", null, new DateTime(2025, 10, 29, 16, 57, 2, 131, DateTimeKind.Local).AddTicks(8588), null, null, "Video talent untuk casting", true, null, null },
                    { 3, "FC003", "Audio Casting", null, new DateTime(2025, 10, 29, 16, 57, 2, 131, DateTimeKind.Local).AddTicks(8591), null, null, "Audio talent untuk casting", true, null, null }
                });
        }
    }
}
