using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternUp.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueStudentApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_StudentApplications_StudentUserId_InternshipId",
                table: "StudentApplications",
                columns: new[] { "StudentUserId", "InternshipId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StudentApplications_StudentUserId_InternshipId",
                table: "StudentApplications");
        }
    }
}
