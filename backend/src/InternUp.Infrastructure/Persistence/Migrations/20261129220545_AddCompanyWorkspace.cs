using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternUp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyWorkspace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoverAlt",
                table: "kompanite",
                type: "varchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CoverImage",
                table: "kompanite",
                type: "varchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "CoverPosition",
                table: "kompanite",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Culture",
                table: "kompanite",
                type: "text",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "kompanite",
                type: "text",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "FoundedYear",
                table: "kompanite",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "History",
                table: "kompanite",
                type: "text",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Logo",
                table: "kompanite",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerUserId",
                table: "kompanite",
                type: "char(36)",
                nullable: true,
                collation: "ascii_general_ci");

            migrationBuilder.AddColumn<string>(
                name: "Size",
                table: "kompanite",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "kompanite",
                type: "varchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "WorkMode",
                table: "kompanite",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Hybrid")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "kerkesat_praktikave",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    InternshipId = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Text = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kerkesat_praktikave", x => x.Id);
                    table.ForeignKey(
                        name: "FK_kerkesat_praktikave_praktikat_InternshipId",
                        column: x => x.InternshipId,
                        principalTable: "praktikat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "perfitimet_kompanive",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CompanyId = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_perfitimet_kompanive", x => x.Id);
                    table.ForeignKey(
                        name: "FK_perfitimet_kompanive_kompanite_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "kompanite",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "pergjegjesite_praktikave",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    InternshipId = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Text = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pergjegjesite_praktikave", x => x.Id);
                    table.ForeignKey(
                        name: "FK_pergjegjesite_praktikave_praktikat_InternshipId",
                        column: x => x.InternshipId,
                        principalTable: "praktikat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "teknologjite_kompanive",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    CompanyId = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teknologjite_kompanive", x => x.Id);
                    table.ForeignKey(
                        name: "FK_teknologjite_kompanive_kompanite_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "kompanite",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_kompanite_OwnerUserId",
                table: "kompanite",
                column: "OwnerUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_kerkesat_praktikave_InternshipId",
                table: "kerkesat_praktikave",
                column: "InternshipId");

            migrationBuilder.CreateIndex(
                name: "IX_perfitimet_kompanive_CompanyId_Name",
                table: "perfitimet_kompanive",
                columns: new[] { "CompanyId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pergjegjesite_praktikave_InternshipId",
                table: "pergjegjesite_praktikave",
                column: "InternshipId");

            migrationBuilder.CreateIndex(
                name: "IX_teknologjite_kompanive_CompanyId_Name",
                table: "teknologjite_kompanive",
                columns: new[] { "CompanyId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_kompanite_Users_OwnerUserId",
                table: "kompanite",
                column: "OwnerUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_kompanite_Users_OwnerUserId",
                table: "kompanite");

            migrationBuilder.DropTable(
                name: "kerkesat_praktikave");

            migrationBuilder.DropTable(
                name: "perfitimet_kompanive");

            migrationBuilder.DropTable(
                name: "pergjegjesite_praktikave");

            migrationBuilder.DropTable(
                name: "teknologjite_kompanive");

            migrationBuilder.DropIndex(
                name: "IX_kompanite_OwnerUserId",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "CoverAlt",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "CoverImage",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "CoverPosition",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "Culture",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "FoundedYear",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "History",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "Logo",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "OwnerUserId",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "Size",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "kompanite");

            migrationBuilder.DropColumn(
                name: "WorkMode",
                table: "kompanite");
        }
    }
}
