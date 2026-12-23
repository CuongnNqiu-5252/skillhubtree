using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillHubTree.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddFileFieldsToSkillResource : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "SkillResources",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileKey",
                table: "SkillResources",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "SkillResources",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FileSizeBytes",
                table: "SkillResources",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "SkillResources");

            migrationBuilder.DropColumn(
                name: "FileKey",
                table: "SkillResources");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "SkillResources");

            migrationBuilder.DropColumn(
                name: "FileSizeBytes",
                table: "SkillResources");
        }
    }
}
