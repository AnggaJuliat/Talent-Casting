using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TalentCasting.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_MstAgency_ToUseGuidAndAudit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trx_HistoryProgram_Mst_Agency_agency_id",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropForeignKey(
                name: "FK_Trx_HistoryProgram_Mst_ManagerTalent_manager_id",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trx_HistoryProgram",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropIndex(
                name: "IX_Trx_HistoryProgram_agency_id",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "address",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "agency_id",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "birth_date",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "birth_place",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "clothes_size",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "education_lvl",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "experience",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "facebook_url",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "full_name",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "gender",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "height_cm",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "instagram_url",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "languages",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "pants_size",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "phone_number",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "photo_file_name",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "photo_file_path",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "physical_traits",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "religion",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "shoes_size",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "skills",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "talent_code",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "twitter_url",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "vehicles",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "weight_kg",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "youtube_url",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "config_file_code",
                table: "Mst_Talent");

            migrationBuilder.RenameColumn(
                name: "subku_id",
                table: "Trx_HistoryProgram",
                newName: "year_of_program");

            migrationBuilder.RenameColumn(
                name: "manager_id",
                table: "Trx_HistoryProgram",
                newName: "program_id");

            migrationBuilder.RenameIndex(
                name: "IX_Trx_HistoryProgram_manager_id",
                table: "Trx_HistoryProgram",
                newName: "IX_Trx_HistoryProgram_program_id");

            migrationBuilder.RenameColumn(
                name: "max_file_size_mb",
                table: "Mst_Talent",
                newName: "religion_id");

            migrationBuilder.RenameColumn(
                name: "file_type",
                table: "Mst_Talent",
                newName: "manager_id");

            migrationBuilder.RenameColumn(
                name: "file_extention",
                table: "Mst_Talent",
                newName: "birth_place");

            migrationBuilder.RenameColumn(
                name: "config_id",
                table: "Mst_Talent",
                newName: "talent_id");

            migrationBuilder.AlterColumn<int>(
                name: "talent_id",
                table: "Trx_HistoryProgram",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "history_program_id",
                table: "Trx_HistoryProgram",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "desc_program",
                table: "Trx_HistoryProgram",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "role_name",
                table: "Trx_HistoryProgram",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "address",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "birth_date",
                table: "Mst_Talent",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "blood_type",
                table: "Mst_Talent",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "education",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "experience",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "facebook_url",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "full_name",
                table: "Mst_Talent",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "gender",
                table: "Mst_Talent",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "height_cm",
                table: "Mst_Talent",
                type: "decimal(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "instagram_url",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "languages",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "pants_size",
                table: "Mst_Talent",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "phone_number",
                table: "Mst_Talent",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "photo_file_name",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "photo_file_path",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "physical_traits",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "relationship_status",
                table: "Mst_Talent",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shirt_size",
                table: "Mst_Talent",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shoes_size",
                table: "Mst_Talent",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "talent_code",
                table: "Mst_Talent",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "twitter_url",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "weight_kg",
                table: "Mst_Talent",
                type: "decimal(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "youtube_url",
                table: "Mst_Talent",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AgencyId",
                table: "Mst_ManagerTalent",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "year_of_production",
                table: "Mst_EventProgram",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "agency_id",
                table: "Mst_Agency",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trx_HistoryProgram",
                table: "Trx_HistoryProgram",
                column: "history_program_id");

            migrationBuilder.CreateIndex(
                name: "IX_Trx_HistoryProgram_talent_id",
                table: "Trx_HistoryProgram",
                column: "talent_id");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_ManagerTalent_AgencyId",
                table: "Mst_ManagerTalent",
                column: "AgencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Mst_ManagerTalent_Mst_Agency_AgencyId",
                table: "Mst_ManagerTalent",
                column: "AgencyId",
                principalTable: "Mst_Agency",
                principalColumn: "agency_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trx_HistoryProgram_Mst_EventProgram_program_id",
                table: "Trx_HistoryProgram",
                column: "program_id",
                principalTable: "Mst_EventProgram",
                principalColumn: "program_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Trx_HistoryProgram_Mst_Talent_talent_id",
                table: "Trx_HistoryProgram",
                column: "talent_id",
                principalTable: "Mst_Talent",
                principalColumn: "talent_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mst_ManagerTalent_Mst_Agency_AgencyId",
                table: "Mst_ManagerTalent");

            migrationBuilder.DropForeignKey(
                name: "FK_Trx_HistoryProgram_Mst_EventProgram_program_id",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropForeignKey(
                name: "FK_Trx_HistoryProgram_Mst_Talent_talent_id",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trx_HistoryProgram",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropIndex(
                name: "IX_Trx_HistoryProgram_talent_id",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropIndex(
                name: "IX_Mst_ManagerTalent_AgencyId",
                table: "Mst_ManagerTalent");

            migrationBuilder.DropColumn(
                name: "history_program_id",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "desc_program",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "role_name",
                table: "Trx_HistoryProgram");

            migrationBuilder.DropColumn(
                name: "address",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "birth_date",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "blood_type",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "education",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "experience",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "facebook_url",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "full_name",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "gender",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "height_cm",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "instagram_url",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "languages",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "pants_size",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "phone_number",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "photo_file_name",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "photo_file_path",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "physical_traits",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "relationship_status",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "shirt_size",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "shoes_size",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "talent_code",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "twitter_url",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "weight_kg",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "youtube_url",
                table: "Mst_Talent");

            migrationBuilder.DropColumn(
                name: "AgencyId",
                table: "Mst_ManagerTalent");

            migrationBuilder.DropColumn(
                name: "year_of_production",
                table: "Mst_EventProgram");

            migrationBuilder.RenameColumn(
                name: "year_of_program",
                table: "Trx_HistoryProgram",
                newName: "subku_id");

            migrationBuilder.RenameColumn(
                name: "program_id",
                table: "Trx_HistoryProgram",
                newName: "manager_id");

            migrationBuilder.RenameIndex(
                name: "IX_Trx_HistoryProgram_program_id",
                table: "Trx_HistoryProgram",
                newName: "IX_Trx_HistoryProgram_manager_id");

            migrationBuilder.RenameColumn(
                name: "religion_id",
                table: "Mst_Talent",
                newName: "max_file_size_mb");

            migrationBuilder.RenameColumn(
                name: "manager_id",
                table: "Mst_Talent",
                newName: "file_type");

            migrationBuilder.RenameColumn(
                name: "birth_place",
                table: "Mst_Talent",
                newName: "file_extention");

            migrationBuilder.RenameColumn(
                name: "talent_id",
                table: "Mst_Talent",
                newName: "config_id");

            migrationBuilder.AlterColumn<int>(
                name: "talent_id",
                table: "Trx_HistoryProgram",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "address",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "agency_id",
                table: "Trx_HistoryProgram",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "birth_date",
                table: "Trx_HistoryProgram",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "birth_place",
                table: "Trx_HistoryProgram",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "clothes_size",
                table: "Trx_HistoryProgram",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "education_lvl",
                table: "Trx_HistoryProgram",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "experience",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "facebook_url",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "full_name",
                table: "Trx_HistoryProgram",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "gender",
                table: "Trx_HistoryProgram",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "height_cm",
                table: "Trx_HistoryProgram",
                type: "decimal(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "instagram_url",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "Trx_HistoryProgram",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "languages",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "pants_size",
                table: "Trx_HistoryProgram",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "phone_number",
                table: "Trx_HistoryProgram",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "photo_file_name",
                table: "Trx_HistoryProgram",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "photo_file_path",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "physical_traits",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "religion",
                table: "Trx_HistoryProgram",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "shoes_size",
                table: "Trx_HistoryProgram",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "skills",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "talent_code",
                table: "Trx_HistoryProgram",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "twitter_url",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "vehicles",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "weight_kg",
                table: "Trx_HistoryProgram",
                type: "decimal(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "youtube_url",
                table: "Trx_HistoryProgram",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "config_file_code",
                table: "Mst_Talent",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "agency_id",
                table: "Mst_Agency",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trx_HistoryProgram",
                table: "Trx_HistoryProgram",
                column: "talent_id");

            migrationBuilder.CreateIndex(
                name: "IX_Trx_HistoryProgram_agency_id",
                table: "Trx_HistoryProgram",
                column: "agency_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Trx_HistoryProgram_Mst_Agency_agency_id",
                table: "Trx_HistoryProgram",
                column: "agency_id",
                principalTable: "Mst_Agency",
                principalColumn: "agency_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Trx_HistoryProgram_Mst_ManagerTalent_manager_id",
                table: "Trx_HistoryProgram",
                column: "manager_id",
                principalTable: "Mst_ManagerTalent",
                principalColumn: "manager_id");
        }
    }
}
