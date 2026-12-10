using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HasanTanvirASP2H.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Museums",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    MuseumCode = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Museums", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Exhibitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    TicketPrice = table.Column<decimal>(type: "numeric", nullable: false),
                    DailyCapacity = table.Column<int>(type: "integer", nullable: false),
                    DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(750)", maxLength: 750, nullable: true),
                    IsOpen = table.Column<bool>(type: "boolean", nullable: false),
                    MuseumId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exhibitions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Exhibitions_Museums_MuseumId",
                        column: x => x.MuseumId,
                        principalTable: "Museums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Museums",
                columns: new[] { "Id", "MuseumCode", "Name" },
                values: new object[,]
                {
                    { 1, "NAT01", "National Museum" },
                    { 2, "ART02", "Art Gallery" },
                    { 3, "SCI03", "Science Center" }
                });

            migrationBuilder.InsertData(
                table: "Exhibitions",
                columns: new[] { "Id", "DailyCapacity", "Description", "DurationMinutes", "IsOpen", "MuseumId", "TicketPrice", "Title" },
                values: new object[,]
                {
                    { 1, 100, "History exhibition", 60, true, 1, 2500m, "Ancient History" },
                    { 2, 150, "Free exhibition", 45, true, 1, 0m, "Free Entry Day" },
                    { 3, 80, "Contemporary art", 90, true, 2, 3500m, "Modern Art" },
                    { 4, 50, "Temporarily closed", 30, false, 2, 2000m, "Closed Exhibit" },
                    { 5, 120, "Science show", 120, true, 3, 4000m, "Space Exploration" },
                    { 6, 60, "Interactive lab", 75, false, 3, 1500m, "Physics Lab" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Exhibitions_MuseumId",
                table: "Exhibitions",
                column: "MuseumId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Exhibitions");
            migrationBuilder.DropTable(name: "Museums");
        }
    }
}
