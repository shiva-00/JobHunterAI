using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobHunter.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPostedDateText : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PostedDateText",
                table: "JobPostings",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PostedDateText",
                table: "JobPostings");
        }
    }
}
