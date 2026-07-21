using System;
using Microsoft.Data.SqlTypes;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusicRecommendationApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Releases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullReleaseEmbedding = table.Column<SqlVector<float>>(type: "vector(1536)", nullable: false),
                    ReleaseDescriptionEmbedding = table.Column<SqlVector<float>>(type: "vector(1536)", nullable: false),
                    ReviewsEmbedding = table.Column<SqlVector<float>>(type: "vector(1536)", nullable: false),
                    TagsEmbedding = table.Column<SqlVector<float>>(type: "vector(1536)", nullable: false),
                    ArtistName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ReleaseName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Releases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReleaseReviews",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReleaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReleaseReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReleaseReviews_Releases_ReleaseId",
                        column: x => x.ReleaseId,
                        principalTable: "Releases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReleaseTags",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReleaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReleaseTags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReleaseTags_Releases_ReleaseId",
                        column: x => x.ReleaseId,
                        principalTable: "Releases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReleaseReviews_ReleaseId",
                table: "ReleaseReviews",
                column: "ReleaseId");

            migrationBuilder.CreateIndex(
                name: "IX_ReleaseTags_ReleaseId",
                table: "ReleaseTags",
                column: "ReleaseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReleaseReviews");

            migrationBuilder.DropTable(
                name: "ReleaseTags");

            migrationBuilder.DropTable(
                name: "Releases");
        }
    }
}
