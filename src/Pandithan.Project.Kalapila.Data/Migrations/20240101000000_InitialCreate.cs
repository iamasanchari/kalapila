using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pandithan.Project.Kalapila.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserDetails",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDetails", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "TopicDetails",
                columns: table => new
                {
                    TopicId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TopicName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedTrackDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopicDetails", x => x.TopicId);
                    table.ForeignKey(
                        name: "FK_TopicDetails_UserDetails_CreatedUserId",
                        column: x => x.CreatedUserId,
                        principalTable: "UserDetails",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CompetorDetails",
                columns: table => new
                {
                    CompetorID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompetorName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedUserId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedTrackDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetorDetails", x => x.CompetorID);
                    table.ForeignKey(
                        name: "FK_CompetorDetails_UserDetails_CreatedUserId",
                        column: x => x.CreatedUserId,
                        principalTable: "UserDetails",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MessageLog",
                columns: table => new
                {
                    MsgId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderId = table.Column<long>(type: "bigint", nullable: false),
                    TopicId = table.Column<long>(type: "bigint", nullable: false),
                    MessgeContent = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    TrackTimeLog = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageLog", x => x.MsgId);
                    table.ForeignKey(
                        name: "FK_MessageLog_UserDetails_SenderId",
                        column: x => x.SenderId,
                        principalTable: "UserDetails",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessageLog_TopicDetails_TopicId",
                        column: x => x.TopicId,
                        principalTable: "TopicDetails",
                        principalColumn: "TopicId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompetorTopicMapping",
                columns: table => new
                {
                    CompMapidd = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TopicId = table.Column<long>(type: "bigint", nullable: false),
                    CompetorId = table.Column<long>(type: "bigint", nullable: false),
                    CreateTrackDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompetorTopicMapping", x => x.CompMapidd);
                    table.ForeignKey(
                        name: "FK_CompetorTopicMapping_TopicDetails_TopicId",
                        column: x => x.TopicId,
                        principalTable: "TopicDetails",
                        principalColumn: "TopicId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompetorTopicMapping_CompetorDetails_CompetorId",
                        column: x => x.CompetorId,
                        principalTable: "CompetorDetails",
                        principalColumn: "CompetorID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FanCompetorMapping",
                columns: table => new
                {
                    FanMapid = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    CompMapid = table.Column<long>(type: "bigint", nullable: false),
                    VotedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FanCompetorMapping", x => x.FanMapid);
                    table.ForeignKey(
                        name: "FK_FanCompetorMapping_UserDetails_UserId",
                        column: x => x.UserId,
                        principalTable: "UserDetails",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FanCompetorMapping_CompetorTopicMapping_CompMapid",
                        column: x => x.CompMapid,
                        principalTable: "CompetorTopicMapping",
                        principalColumn: "CompMapidd",
                        onDelete: ReferentialAction.Cascade);
                });

            // ── Indexes ────────────────────────────────────────────────────────
            migrationBuilder.CreateIndex(
                name: "IX_UserDetails_UserName",
                table: "UserDetails",
                column: "UserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TopicDetails_TopicName",
                table: "TopicDetails",
                column: "TopicName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TopicDetails_CreatedUserId",
                table: "TopicDetails",
                column: "CreatedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetorDetails_CreatedUserId",
                table: "CompetorDetails",
                column: "CreatedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageLog_SenderId",
                table: "MessageLog",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageLog_TopicId",
                table: "MessageLog",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetorTopicMapping_TopicId",
                table: "CompetorTopicMapping",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_CompetorTopicMapping_CompetorId",
                table: "CompetorTopicMapping",
                column: "CompetorId");

            migrationBuilder.CreateIndex(
                name: "IX_FanCompetorMapping_UserId_CompMapid",
                table: "FanCompetorMapping",
                columns: new[] { "UserId", "CompMapid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FanCompetorMapping_CompMapid",
                table: "FanCompetorMapping",
                column: "CompMapid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "FanCompetorMapping");
            migrationBuilder.DropTable(name: "CompetorTopicMapping");
            migrationBuilder.DropTable(name: "MessageLog");
            migrationBuilder.DropTable(name: "CompetorDetails");
            migrationBuilder.DropTable(name: "TopicDetails");
            migrationBuilder.DropTable(name: "UserDetails");
        }
    }
}
