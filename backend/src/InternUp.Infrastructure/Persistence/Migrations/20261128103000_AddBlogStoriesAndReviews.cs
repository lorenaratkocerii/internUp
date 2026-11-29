using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternUp.Infrastructure.Persistence.Migrations;

[DbContext(typeof(InternUpDbContext))]
[Migration("20261128103000_AddBlogStoriesAndReviews")]
public partial class AddBlogStoriesAndReviews : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "BlogStories",
            columns: table => new
            {
                Id = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                AuthorUserId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                Title = table.Column<string>(type: "varchar(110)", maxLength: 110, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                Excerpt = table.Column<string>(type: "varchar(220)", maxLength: 220, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                ContentJson = table.Column<string>(type: "longtext", nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                Category = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                Field = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                CoverImage = table.Column<string>(type: "longtext", nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                CoverAlt = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                AuthorName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                AuthorUniversity = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                AuthorStudyProgram = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                AuthorEmail = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                Anonymous = table.Column<bool>(type: "tinyint(1)", nullable: false),
                Verified = table.Column<bool>(type: "tinyint(1)", nullable: false),
                VerifiedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: true),
                CompanyId = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true).Annotation("MySql:CharSet", "utf8mb4"),
                CompanyName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                Position = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                DurationMonths = table.Column<int>(type: "int", nullable: false),
                WorkMode = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                Location = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                ChallengesJson = table.Column<string>(type: "longtext", nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                SkillsJson = table.Column<string>(type: "longtext", nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                PublishedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
                Featured = table.Column<bool>(type: "tinyint(1)", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BlogStories", x => x.Id);
                table.ForeignKey("FK_BlogStories_Users_AuthorUserId", x => x.AuthorUserId, "Users", "Id", onDelete: ReferentialAction.SetNull);
            }).Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex("IX_BlogStories_AuthorUserId", "BlogStories", "AuthorUserId");
        migrationBuilder.CreateIndex("IX_BlogStories_Category", "BlogStories", "Category");
        migrationBuilder.CreateIndex("IX_BlogStories_Featured", "BlogStories", "Featured");
        migrationBuilder.CreateIndex("IX_BlogStories_PublishedAt", "BlogStories", "PublishedAt");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("BlogStories");
    }
}
