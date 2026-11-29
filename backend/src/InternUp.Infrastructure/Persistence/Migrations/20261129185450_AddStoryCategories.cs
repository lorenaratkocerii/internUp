using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternUp.Infrastructure.Persistence.Migrations;

public partial class AddStoryCategories : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "StoryCategories",
            columns: table => new
            {
                Id = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                Title = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                Icon = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false).Annotation("MySql:CharSet", "utf8mb4"),
                DisplayOrder = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetime(6)", nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_StoryCategories", category => category.Id))
            .Annotation("MySql:CharSet", "utf8mb4");

        var seededAt = new DateTimeOffset(2026, 11, 29, 0, 0, 0, TimeSpan.Zero);
        migrationBuilder.InsertData(
            table: "StoryCategories",
            columns: new[] { "Id", "Title", "Description", "Icon", "DisplayOrder", "IsActive", "CreatedAt" },
            columnTypes: new[] { "varchar(100)", "varchar(120)", "varchar(500)", "varchar(80)", "int", "tinyint(1)", "datetime(6)" },
            values: new object[,]
            {
                { "first-internship", "Praktika ime e par\u00eb", "Hapi i par\u00eb n\u00eb tregun e pun\u00ebs.", "Rocket", 1, true, seededAt },
                { "day-at-work", "Nj\u00eb dit\u00eb pune", "Si duket nj\u00eb dit\u00eb e zakonshme pune.", "CalendarDays", 2, true, seededAt },
                { "skills-learned", "Aft\u00ebsit\u00eb q\u00eb m\u00ebsova", "Aft\u00ebsit\u00eb q\u00eb i fitova gjat\u00eb praktik\u00ebs.", "GraduationCap", 3, true, seededAt },
                { "application-diaries", "Ditari i aplikimeve", "Nga CV-ja deri te intervista.", "NotebookPen", 4, true, seededAt },
                { "lessons-i-wish-i-knew", "M\u00ebsime q\u00eb do t'i dija m\u00eb her\u00ebt", "Gj\u00ebrat q\u00eb do t'i dija m\u00eb her\u00ebt.", "Lightbulb", 5, true, seededAt },
                { "intern-to-employee", "Nga praktikant n\u00eb punonj\u00ebs", "Kur praktika kthehet n\u00eb pun\u00eb.", "BriefcaseBusiness", 6, true, seededAt },
                { "internship-vs-expectations", "Pritjet kundrejt realitetit", "\u00c7far\u00eb prisja dhe \u00e7far\u00eb gjeta.", "Scale", 7, true, seededAt },
            });

        migrationBuilder.Sql("INSERT INTO StoryCategories (Id, Title, Description, Icon, DisplayOrder, IsActive, CreatedAt) SELECT DISTINCT s.Category, s.Category, 'Kategoria e historise', 'NotebookPen', 100, 1, UTC_TIMESTAMP(6) FROM BlogStories s LEFT JOIN StoryCategories c ON c.Id = s.Category WHERE c.Id IS NULL;");

        migrationBuilder.AddColumn<string>(name: "CategoryId", table: "BlogStories", type: "varchar(100)", maxLength: 100,
            nullable: true).Annotation("MySql:CharSet", "utf8mb4");
        migrationBuilder.Sql("UPDATE BlogStories SET CategoryId = Category;");
        migrationBuilder.AlterColumn<string>(name: "CategoryId", table: "BlogStories", type: "varchar(100)", maxLength: 100,
            nullable: false, oldClrType: typeof(string), oldType: "varchar(100)", oldMaxLength: 100, oldNullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");
        migrationBuilder.DropIndex(name: "IX_BlogStories_Category", table: "BlogStories");
        migrationBuilder.DropColumn(name: "Category", table: "BlogStories");
        migrationBuilder.CreateIndex(name: "IX_BlogStories_CategoryId", table: "BlogStories", column: "CategoryId");
        migrationBuilder.CreateIndex(name: "IX_StoryCategories_IsActive_DisplayOrder", table: "StoryCategories", columns: new[] { "IsActive", "DisplayOrder" });
        migrationBuilder.AddForeignKey(name: "FK_BlogStories_StoryCategories_CategoryId", table: "BlogStories", column: "CategoryId",
            principalTable: "StoryCategories", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(name: "FK_BlogStories_StoryCategories_CategoryId", table: "BlogStories");
        migrationBuilder.DropIndex(name: "IX_BlogStories_CategoryId", table: "BlogStories");
        migrationBuilder.AddColumn<string>(name: "Category", table: "BlogStories", type: "varchar(60)", maxLength: 60,
            nullable: true).Annotation("MySql:CharSet", "utf8mb4");
        migrationBuilder.Sql("UPDATE BlogStories SET Category = CategoryId;");
        migrationBuilder.AlterColumn<string>(name: "Category", table: "BlogStories", type: "varchar(60)", maxLength: 60,
            nullable: false, oldClrType: typeof(string), oldType: "varchar(60)", oldMaxLength: 60, oldNullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");
        migrationBuilder.DropColumn(name: "CategoryId", table: "BlogStories");
        migrationBuilder.DropTable(name: "StoryCategories");
        migrationBuilder.CreateIndex(name: "IX_BlogStories_Category", table: "BlogStories", column: "Category");
    }
}
