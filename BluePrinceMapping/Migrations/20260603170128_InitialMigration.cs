using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BluePrinceMapping.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Colour",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    RoomAssociation = table.Column<string>(type: "TEXT", nullable: false),
                    HexValue = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Colour", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Maps",
                columns: table => new
                {
                    Day = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maps", x => x.Day);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    ColourId = table.Column<int>(type: "INTEGER", nullable: false),
                    Boon = table.Column<string>(type: "TEXT", nullable: true),
                    Cost = table.Column<string>(type: "TEXT", nullable: true),
                    BaseDoorDirection = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Nodes",
                columns: table => new
                {
                    Day = table.Column<int>(type: "INTEGER", nullable: false),
                    Rank = table.Column<int>(type: "INTEGER", nullable: false),
                    Column = table.Column<int>(type: "INTEGER", nullable: false),
                    LetterPuzzle = table.Column<char>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    RoomId = table.Column<int>(type: "INTEGER", nullable: true),
                    RotationDegrees = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nodes", x => new { x.Day, x.Rank, x.Column });
                    table.ForeignKey(
                        name: "FK_Nodes_Maps_Day",
                        column: x => x.Day,
                        principalTable: "Maps",
                        principalColumn: "Day",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Nodes_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Colour",
                columns: new[] { "Id", "HexValue", "Name", "RoomAssociation" },
                values: new object[,]
                {
                    { 1, "#00598b", "Blue", "Miscellaneous" },
                    { 2, "#523852", "Pink", "Bedrooms" },
                    { 3, "#894f21", "Brown", "Hallways" },
                    { 4, "#24532f", "Green", "Gardens" },
                    { 5, "#8b7d44", "Gold", "Shops" },
                    { 6, "#8b0000", "Red", "Negative" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "BaseDoorDirection", "Boon", "ColourId", "Cost", "Name" },
                values: new object[,]
                {
                    { 1, 15, null, 1, null, "Entrance Hall" },
                    { 2, 15, null, 1, null, "Antechamber" },
                    { 3, 14, null, 1, null, "The Foundation" },
                    { 4, 5, null, 1, null, "Spare Room" },
                    { 5, 12, null, 1, null, "Rotunda" },
                    { 6, 12, null, 1, null, "Parlor" },
                    { 7, 12, null, 1, null, "Billiard Room" },
                    { 8, 4, null, 1, null, "Closet" },
                    { 9, 4, null, 1, null, "Walk-In Closet" },
                    { 10, 4, null, 1, null, "Attic" },
                    { 11, 4, null, 1, null, "Storeroom" },
                    { 12, 12, null, 1, null, "Nook" },
                    { 13, 4, null, 1, null, "Garage" },
                    { 14, 12, null, 1, null, "Music Room" },
                    { 15, 5, null, 1, null, "Locker Room" },
                    { 16, 14, null, 1, null, "Den" },
                    { 17, 4, null, 1, null, "Wine Cellar" },
                    { 18, 5, null, 1, null, "Ballroom" },
                    { 19, 12, null, 1, null, "Pantry" },
                    { 20, 5, null, 1, null, "Rumpus Room" },
                    { 21, 4, null, 1, null, "Vault" },
                    { 22, 12, null, 1, null, "Office" },
                    { 23, 14, null, 1, null, "Drawing Room" },
                    { 24, 4, null, 1, null, "Study" },
                    { 25, 12, null, 1, null, "Library" },
                    { 26, 4, null, 1, null, "Chamber Of Mirrors" },
                    { 27, 14, null, 1, null, "The Pool" },
                    { 28, 5, null, 1, null, "Drafting Studio" },
                    { 29, 4, null, 1, null, "Utilitiy Closet" },
                    { 30, 13, null, 1, null, "Boiler Room" },
                    { 31, 12, null, 1, null, "Pump Room" },
                    { 32, 14, null, 1, null, "Security" },
                    { 33, 5, null, 1, null, "Workshop" },
                    { 34, 12, null, 1, null, "Laboratory" },
                    { 35, 12, null, 1, null, "Laboratory" },
                    { 36, 4, "Tomorrow, you will start the day with 20 extra steps", 1, null, "Sauna" },
                    { 37, 4, "Check one item and retrieve one item on another day", 1, null, "Coat Check" },
                    { 38, 4, "A package will be delivered here the day after drafting this room", 1, null, "Mail Room" },
                    { 39, 4, null, 1, null, "Freezer" },
                    { 40, 14, null, 1, null, "Dining Room" },
                    { 41, 12, null, 1, null, "Observatory" },
                    { 42, 14, null, 1, null, "Conference Room" },
                    { 43, 14, null, 1, null, "Aquarium" },
                    { 44, 12, null, 2, null, "Bedroom" },
                    { 45, 12, null, 2, null, "Boudoir" },
                    { 46, 4, null, 2, null, "Guest Bedroom" },
                    { 47, 4, null, 2, null, "Nursery" },
                    { 48, 4, null, 2, null, "Servant's Quarters" },
                    { 49, 4, null, 2, null, "Bunk Room" },
                    { 50, 4, null, 2, null, "The Ladyship's Chamber" },
                    { 51, 4, null, 2, null, "Master Bedroom" },
                    { 52, 14, null, 3, null, "Hallway" },
                    { 53, 14, null, 3, null, "West Wing Hall" },
                    { 54, 14, null, 3, null, "East Wing Hall" },
                    { 55, 5, null, 3, null, "Corridor" },
                    { 56, 15, null, 3, null, "Passageway" },
                    { 57, 5, null, 3, null, "Secret Passage" },
                    { 58, 5, null, 3, null, "Foyer" },
                    { 59, 15, null, 3, null, "Great Hall" },
                    { 60, 4, null, 4, null, "Terrace" },
                    { 61, 12, null, 4, null, "Patio" },
                    { 62, 14, null, 4, null, "Courtyard" },
                    { 63, 15, null, 4, null, "Cloister" },
                    { 64, 5, null, 4, null, "Veranda" },
                    { 65, 4, null, 4, null, "Greenhouse" },
                    { 66, 12, null, 5, null, "Commissary" },
                    { 67, 12, null, 5, null, "Kitchen" },
                    { 68, 4, null, 5, null, "Locksmith" },
                    { 69, 5, null, 5, null, "Showroom" },
                    { 70, 4, null, 5, null, "Laundry Room" },
                    { 71, 4, null, 6, null, "Lavatory" },
                    { 72, 14, null, 6, null, "Chapel" },
                    { 73, 12, null, 6, null, "Maid's Chamber" },
                    { 74, 15, null, 6, null, "Archives" },
                    { 75, 14, null, 6, null, "Gymnasium" },
                    { 76, 14, null, 6, null, "Darkroom" },
                    { 77, 15, null, 6, null, "Weight Room" },
                    { 78, 4, null, 6, null, "Furnace" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Nodes_RoomId",
                table: "Nodes",
                column: "RoomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Colour");

            migrationBuilder.DropTable(
                name: "Nodes");

            migrationBuilder.DropTable(
                name: "Maps");

            migrationBuilder.DropTable(
                name: "Rooms");
        }
    }
}
