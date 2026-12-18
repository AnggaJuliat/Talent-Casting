using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TalentCasting.Core.Migrations
{
    /// <inheritdoc />
    public partial class Change_AgencyId_ToGuid_v2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Drop Primary Key dulu
            migrationBuilder.DropPrimaryKey(
                name: "PK_Mst_Agency",
                table: "Mst_Agency");

            // 2. Drop kolom lama
            migrationBuilder.DropColumn(
                name: "agency_id",
                table: "Mst_Agency");

            // 3. Tambah kolom baru pakai Guid
            migrationBuilder.AddColumn<Guid>(
                name: "agency_id",
                table: "Mst_Agency",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()");

            // 4. Tambah lagi primary key-nya
            migrationBuilder.AddPrimaryKey(
                name: "PK_Mst_Agency",
                table: "Mst_Agency",
                column: "agency_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
      name: "PK_Mst_Agency",
      table: "Mst_Agency");

            migrationBuilder.DropColumn(
                name: "agency_id",
                table: "Mst_Agency");

            migrationBuilder.AddColumn<int>(
                name: "agency_id",
                table: "Mst_Agency",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Mst_Agency",
                table: "Mst_Agency",
                column: "agency_id");
        }
    }
}
