using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpeedCubeTimerAPI.Repository.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cubes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CubeType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CustomType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsStickerless = table.Column<bool>(type: "boolean", nullable: false),
                    IsMini = table.Column<bool>(type: "boolean", nullable: false),
                    ColorScheme = table.Column<string>(type: "character varying(95)", maxLength: 95, nullable: true),
                    BaseColor = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cubes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CubeId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Event = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sessions_cubes_CubeId",
                        column: x => x.CubeId,
                        principalTable: "cubes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "times",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CubeId = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    RawMilliseconds = table.Column<long>(type: "bigint", nullable: true),
                    Penalty = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    InspectionPenalty = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    PenaltySeconds = table.Column<int>(type: "integer", nullable: true),
                    Comment = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Solution = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    MultiSolved = table.Column<int>(type: "integer", nullable: true),
                    MultiAttempted = table.Column<int>(type: "integer", nullable: true),
                    ScrambleMovements = table.Column<string>(type: "character varying(5000)", maxLength: 5000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_times", x => x.Id);
                    table.ForeignKey(
                        name: "FK_times_cubes_CubeId",
                        column: x => x.CubeId,
                        principalTable: "cubes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_times_sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_cubes_CreatedAt",
                table: "cubes",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_sessions_CubeId_CreatedAt",
                table: "sessions",
                columns: new[] { "CubeId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_times_CubeId",
                table: "times",
                column: "CubeId");

            migrationBuilder.CreateIndex(
                name: "IX_times_SessionId_CreatedAt",
                table: "times",
                columns: new[] { "SessionId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "times");

            migrationBuilder.DropTable(
                name: "sessions");

            migrationBuilder.DropTable(
                name: "cubes");
        }
    }
}
