using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternUp.Infrastructure.Persistence.Migrations;

public partial class RemoveBlogReviewsAddStoryViews : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(name: "ViewCount", table: "BlogStories", type: "int", nullable: false, defaultValue: 0);
        migrationBuilder.CreateIndex(name: "IX_BlogStories_ViewCount", table: "BlogStories", column: "ViewCount");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(name: "IX_BlogStories_ViewCount", table: "BlogStories");
        migrationBuilder.DropColumn(name: "ViewCount", table: "BlogStories");
    }
}
