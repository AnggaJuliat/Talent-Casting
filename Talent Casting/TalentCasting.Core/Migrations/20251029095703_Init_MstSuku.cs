using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalentCasting.Core.Migrations
{
    /// <inheritdoc />
    public partial class Init_MstSuku : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Mst_AgeCategory",
                columns: table => new
                {
                    age_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    age_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    age_min = table.Column<int>(type: "int", nullable: true),
                    age_max = table.Column<int>(type: "int", nullable: true),
                    description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_AgeCategory", x => x.age_id);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Agency",
                columns: table => new
                {
                    agency_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    agency_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    agency_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    agency_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    agency_telp = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Agency", x => x.agency_id);
                });

            migrationBuilder.CreateTable(
                name: "Mst_BudgetStatus",
                columns: table => new
                {
                    status_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    status_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    status_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    status_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_BudgetStatus", x => x.status_id);
                });

            migrationBuilder.CreateTable(
                name: "Mst_EventProgram",
                columns: table => new
                {
                    program_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    program_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    program_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    program_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    image_file_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    image_file_path = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    image_file_ext = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    image_file_size_kb = table.Column<int>(type: "int", nullable: true),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_EventProgram", x => x.program_id);
                });

            migrationBuilder.CreateTable(
                name: "Mst_FileCategory",
                columns: table => new
                {
                    category_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    category_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    category_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_FileCategory", x => x.category_id);
                });

            migrationBuilder.CreateTable(
                name: "Mst_ManagerTalent",
                columns: table => new
                {
                    manager_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    manager_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    manager_name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    manager_telp = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    agency_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_ManagerTalent", x => x.manager_id);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Suku",
                columns: table => new
                {
                    suku_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    suku_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    suku_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Suku", x => x.suku_id);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Talent",
                columns: table => new
                {
                    config_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    config_file_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    file_type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    file_extention = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    max_file_size_mb = table.Column<int>(type: "int", nullable: true),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Talent", x => x.config_id);
                });

            migrationBuilder.CreateTable(
                name: "Mst_UserGroup",
                columns: table => new
                {
                    group_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    group_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    group_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    group_desc = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_UserGroup", x => x.group_id);
                });

            migrationBuilder.CreateTable(
                name: "Sys_FileUploadConfig",
                columns: table => new
                {
                    config_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    config_file_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    file_type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    file_extention = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    max_file_size_mb = table.Column<int>(type: "int", nullable: true),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_FileUploadConfig", x => x.config_id);
                });

            migrationBuilder.CreateTable(
                name: "Talent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Gender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    Skill = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Talent", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trx_HistoryProgram",
                columns: table => new
                {
                    talent_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    talent_code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    full_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    birth_place = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    birth_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    physical_traits = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    phone_number = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    subku_id = table.Column<int>(type: "int", nullable: true),
                    religion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    education_lvl = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    height_cm = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    weight_kg = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    clothes_size = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    pants_size = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    shoes_size = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    agency_id = table.Column<int>(type: "int", nullable: true),
                    manager_id = table.Column<int>(type: "int", nullable: true),
                    address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    skills = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    experience = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    languages = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    vehicles = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    youtube_url = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    instagram_url = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    facebook_url = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    twitter_url = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    photo_file_name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    photo_file_path = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    is_delete = table.Column<bool>(type: "bit", nullable: false),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trx_HistoryProgram", x => x.talent_id);
                    table.ForeignKey(
                        name: "FK_Trx_HistoryProgram_Mst_Agency_agency_id",
                        column: x => x.agency_id,
                        principalTable: "Mst_Agency",
                        principalColumn: "agency_id");
                    table.ForeignKey(
                        name: "FK_Trx_HistoryProgram_Mst_ManagerTalent_manager_id",
                        column: x => x.manager_id,
                        principalTable: "Mst_ManagerTalent",
                        principalColumn: "manager_id");
                });

            migrationBuilder.CreateTable(
                name: "Trx_TalentUpload",
                columns: table => new
                {
                    upload_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    talent_id = table.Column<int>(type: "int", nullable: false),
                    category_id = table.Column<int>(type: "int", nullable: true),
                    file_type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    file_name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    file_path = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    file_url = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    file_extension = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    file_size_kb = table.Column<int>(type: "int", nullable: true),
                    upload_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    uploaded_by = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trx_TalentUpload", x => x.upload_id);
                    table.ForeignKey(
                        name: "FK_Trx_TalentUpload_Mst_FileCategory_category_id",
                        column: x => x.category_id,
                        principalTable: "Mst_FileCategory",
                        principalColumn: "category_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Trx_TalentUpload_Mst_Talent_talent_id",
                        column: x => x.talent_id,
                        principalTable: "Mst_Talent",
                        principalColumn: "config_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Mst_User",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    user_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    user_fullname = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    user_email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    user_password = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    user_unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    group_id = table.Column<int>(type: "int", nullable: true),
                    last_login_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_locked = table.Column<bool>(type: "bit", nullable: false),
                    is_ldap = table.Column<bool>(type: "bit", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_User", x => x.user_id);
                    table.ForeignKey(
                        name: "FK_Mst_User_Mst_UserGroup_group_id",
                        column: x => x.group_id,
                        principalTable: "Mst_UserGroup",
                        principalColumn: "group_id");
                });

            migrationBuilder.CreateTable(
                name: "Trx_BudgetTalent",
                columns: table => new
                {
                    budget_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    talent_id = table.Column<int>(type: "int", nullable: true),
                    budget_date = table.Column<DateTime>(type: "date", nullable: true),
                    program_desc = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    production_house = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    budget_amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    budget_status_id = table.Column<int>(type: "int", nullable: true),
                    remarks = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    is_delete = table.Column<bool>(type: "bit", nullable: false),
                    created_by = table.Column<int>(type: "int", nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<int>(type: "int", nullable: true),
                    updated_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    deleted_by = table.Column<int>(type: "int", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trx_BudgetTalent", x => x.budget_id);
                    table.ForeignKey(
                        name: "FK_Trx_BudgetTalent_Mst_BudgetStatus_budget_status_id",
                        column: x => x.budget_status_id,
                        principalTable: "Mst_BudgetStatus",
                        principalColumn: "status_id");
                    table.ForeignKey(
                        name: "FK_Trx_BudgetTalent_Talent_talent_id",
                        column: x => x.talent_id,
                        principalTable: "Talent",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Log_ActivityUser",
                columns: table => new
                {
                    log_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: true),
                    user_name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    menu_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    action_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    record_id = table.Column<int>(type: "int", nullable: true),
                    record_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ip_address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    created_date = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Log_ActivityUser", x => x.log_id);
                    table.ForeignKey(
                        name: "FK_Log_ActivityUser_Mst_User_user_id",
                        column: x => x.user_id,
                        principalTable: "Mst_User",
                        principalColumn: "user_id");
                });

            migrationBuilder.InsertData(
                table: "Mst_FileCategory",
                columns: new[] { "category_id", "category_code", "category_name", "created_by", "created_date", "deleted_by", "deleted_date", "description", "is_active", "updated_by", "updated_date" },
                values: new object[,]
                {
                    { 1, "FC001", "Photo Casting", null, new DateTime(2025, 10, 29, 16, 57, 2, 131, DateTimeKind.Local).AddTicks(8021), null, null, "Foto talent untuk casting", true, null, null },
                    { 2, "FC002", "Video Casting", null, new DateTime(2025, 10, 29, 16, 57, 2, 131, DateTimeKind.Local).AddTicks(8588), null, null, "Video talent untuk casting", true, null, null },
                    { 3, "FC003", "Audio Casting", null, new DateTime(2025, 10, 29, 16, 57, 2, 131, DateTimeKind.Local).AddTicks(8591), null, null, "Audio talent untuk casting", true, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Log_ActivityUser_user_id",
                table: "Log_ActivityUser",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_User_group_id",
                table: "Mst_User",
                column: "group_id");

            migrationBuilder.CreateIndex(
                name: "IX_Trx_BudgetTalent_budget_status_id",
                table: "Trx_BudgetTalent",
                column: "budget_status_id");

            migrationBuilder.CreateIndex(
                name: "IX_Trx_BudgetTalent_talent_id",
                table: "Trx_BudgetTalent",
                column: "talent_id");

            migrationBuilder.CreateIndex(
                name: "IX_Trx_HistoryProgram_agency_id",
                table: "Trx_HistoryProgram",
                column: "agency_id");

            migrationBuilder.CreateIndex(
                name: "IX_Trx_HistoryProgram_manager_id",
                table: "Trx_HistoryProgram",
                column: "manager_id");

            migrationBuilder.CreateIndex(
                name: "IX_Trx_TalentUpload_category_id",
                table: "Trx_TalentUpload",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_Trx_TalentUpload_talent_id",
                table: "Trx_TalentUpload",
                column: "talent_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Log_ActivityUser");

            migrationBuilder.DropTable(
                name: "Mst_AgeCategory");

            migrationBuilder.DropTable(
                name: "Mst_EventProgram");

            migrationBuilder.DropTable(
                name: "Mst_Suku");

            migrationBuilder.DropTable(
                name: "Sys_FileUploadConfig");

            migrationBuilder.DropTable(
                name: "Trx_BudgetTalent");

            migrationBuilder.DropTable(
                name: "Trx_HistoryProgram");

            migrationBuilder.DropTable(
                name: "Trx_TalentUpload");

            migrationBuilder.DropTable(
                name: "Mst_User");

            migrationBuilder.DropTable(
                name: "Mst_BudgetStatus");

            migrationBuilder.DropTable(
                name: "Talent");

            migrationBuilder.DropTable(
                name: "Mst_Agency");

            migrationBuilder.DropTable(
                name: "Mst_ManagerTalent");

            migrationBuilder.DropTable(
                name: "Mst_FileCategory");

            migrationBuilder.DropTable(
                name: "Mst_Talent");

            migrationBuilder.DropTable(
                name: "Mst_UserGroup");
        }
    }
}
