using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BluePrinceMapping.Migrations
{
    /// <inheritdoc />
    public partial class AddingMapLevelRank : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAccessible",
                table: "Nodes",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Rank",
                table: "Maps",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_ColourId",
                table: "Rooms",
                column: "ColourId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_Colour_ColourId",
                table: "Rooms",
                column: "ColourId",
                principalTable: "Colour",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Colour_ColourId",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_ColourId",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "IsAccessible",
                table: "Nodes");

            migrationBuilder.DropColumn(
                name: "Rank",
                table: "Maps");
        }
    }
}
