using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillHubTree.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixSkillTreeOwnerForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillTrees_Users_Id",
                table: "SkillTrees");

            migrationBuilder.CreateIndex(
                name: "IX_SkillTrees_OwnerId",
                table: "SkillTrees",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillTrees_Users_OwnerId",
                table: "SkillTrees",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SkillTrees_Users_OwnerId",
                table: "SkillTrees");

            migrationBuilder.DropIndex(
                name: "IX_SkillTrees_OwnerId",
                table: "SkillTrees");

            migrationBuilder.AddForeignKey(
                name: "FK_SkillTrees_Users_Id",
                table: "SkillTrees",
                column: "Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
