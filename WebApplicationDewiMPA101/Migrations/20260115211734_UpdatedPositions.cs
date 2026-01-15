using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplicationDewiMPA101.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedPositions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeamMembers_Postions_PositionId",
                table: "TeamMembers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Postions",
                table: "Postions");

            migrationBuilder.RenameTable(
                name: "Postions",
                newName: "Positions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Positions",
                table: "Positions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TeamMembers_Positions_PositionId",
                table: "TeamMembers",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeamMembers_Positions_PositionId",
                table: "TeamMembers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Positions",
                table: "Positions");

            migrationBuilder.RenameTable(
                name: "Positions",
                newName: "Postions");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Postions",
                table: "Postions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TeamMembers_Postions_PositionId",
                table: "TeamMembers",
                column: "PositionId",
                principalTable: "Postions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
