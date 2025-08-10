using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MoodBoost.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Moods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Emoji = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Moods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoodId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Quotes_Moods_MoodId",
                        column: x => x.MoodId,
                        principalTable: "Moods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Moods",
                columns: new[] { "Id", "Emoji", "Name" },
                values: new object[,]
                {
                    { 1, "😊", "Happy" },
                    { 2, "😢", "Sad" },
                    { 3, "💪", "Motivated" }
                });

            migrationBuilder.InsertData(
                table: "Quotes",
                columns: new[] { "Id", "MoodId", "Text" },
                values: new object[,]
                {
                    { 1, 1, "Happiness is a choice you make every day." },
                    { 2, 1, "Smile — it’s contagious!" },
                    { 3, 1, "Enjoy the little things." },
                    { 4, 1, "Every day may not be good, but there’s something good in every day." },
                    { 5, 1, "Choose joy over worry." },
                    { 6, 2, "This too shall pass." },
                    { 7, 2, "Crying is a sign of strength, not weakness." },
                    { 8, 2, "Even the darkest night will end and the sun will rise." },
                    { 9, 2, "It’s okay to not be okay." },
                    { 10, 2, "Your feelings are valid." },
                    { 11, 3, "Push yourself, because no one else is going to do it for you." },
                    { 12, 3, "Dream it. Wish it. Do it." },
                    { 13, 3, "Great things never come from comfort zones." },
                    { 14, 3, "Success doesn’t just find you. You have to go out and get it." },
                    { 15, 3, "Don’t stop until you’re proud." }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Quotes_MoodId",
                table: "Quotes",
                column: "MoodId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Quotes");

            migrationBuilder.DropTable(
                name: "Moods");
        }
    }
}
