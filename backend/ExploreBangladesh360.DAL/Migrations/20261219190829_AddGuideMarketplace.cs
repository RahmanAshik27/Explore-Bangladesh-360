using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExploreBangladesh360.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddGuideMarketplace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GuideApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Motivation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ExperienceYears = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReviewedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideApplications", x => x.Id);
                    table.CheckConstraint("CK_GuideApplication_ExperienceYears", "[ExperienceYears] >= 0");
                    table.CheckConstraint("CK_GuideApplication_Status", "[Status] BETWEEN 1 AND 4");
                    table.ForeignKey(
                        name: "FK_GuideApplications_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GuideProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ExperienceYears = table.Column<int>(type: "int", nullable: false),
                    DailyRate = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MaxGroupSize = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideProfiles", x => x.Id);
                    table.CheckConstraint("CK_GuideProfile_DailyRate", "[DailyRate] >= 0");
                    table.CheckConstraint("CK_GuideProfile_ExperienceYears", "[ExperienceYears] >= 0");
                    table.CheckConstraint("CK_GuideProfile_MaxGroupSize", "[MaxGroupSize] > 0");
                    table.ForeignKey(
                        name: "FK_GuideProfiles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GuideAvailabilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideProfileId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideAvailabilities", x => x.Id);
                    table.CheckConstraint("CK_GuideAvailability_Dates", "[EndDate] >= [StartDate]");
                    table.ForeignKey(
                        name: "FK_GuideAvailabilities_GuideProfiles_GuideProfileId",
                        column: x => x.GuideProfileId,
                        principalTable: "GuideProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GuideBookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideProfileId = table.Column<int>(type: "int", nullable: false),
                    TouristUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GroupSize = table.Column<int>(type: "int", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SpecialRequests = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideBookings", x => x.Id);
                    table.CheckConstraint("CK_GuideBooking_Dates", "[EndDate] >= [StartDate]");
                    table.CheckConstraint("CK_GuideBooking_GroupSize", "[GroupSize] > 0");
                    table.CheckConstraint("CK_GuideBooking_Status", "[Status] BETWEEN 1 AND 5");
                    table.CheckConstraint("CK_GuideBooking_TotalPrice", "[TotalPrice] >= 0");
                    table.ForeignKey(
                        name: "FK_GuideBookings_AspNetUsers_TouristUserId",
                        column: x => x.TouristUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GuideBookings_GuideProfiles_GuideProfileId",
                        column: x => x.GuideProfileId,
                        principalTable: "GuideProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GuideLanguages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideProfileId = table.Column<int>(type: "int", nullable: false),
                    LanguageName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideLanguages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GuideLanguages_GuideProfiles_GuideProfileId",
                        column: x => x.GuideProfileId,
                        principalTable: "GuideProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GuideServiceAreas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GuideProfileId = table.Column<int>(type: "int", nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GuideServiceAreas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GuideServiceAreas_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GuideServiceAreas_GuideProfiles_GuideProfileId",
                        column: x => x.GuideProfileId,
                        principalTable: "GuideProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GuideApplications_Status",
                table: "GuideApplications",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_GuideApplications_UserId",
                table: "GuideApplications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_GuideAvailabilities_GuideProfileId_StartDate_EndDate",
                table: "GuideAvailabilities",
                columns: new[] { "GuideProfileId", "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_GuideBookings_GuideProfileId_Status_StartDate_EndDate",
                table: "GuideBookings",
                columns: new[] { "GuideProfileId", "Status", "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_GuideBookings_TouristUserId_Status",
                table: "GuideBookings",
                columns: new[] { "TouristUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_GuideLanguages_GuideProfileId_LanguageName",
                table: "GuideLanguages",
                columns: new[] { "GuideProfileId", "LanguageName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GuideProfiles_IsPublished_IsActive",
                table: "GuideProfiles",
                columns: new[] { "IsPublished", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_GuideProfiles_UserId",
                table: "GuideProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GuideServiceAreas_DistrictId",
                table: "GuideServiceAreas",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_GuideServiceAreas_GuideProfileId_DistrictId",
                table: "GuideServiceAreas",
                columns: new[] { "GuideProfileId", "DistrictId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GuideApplications");

            migrationBuilder.DropTable(
                name: "GuideAvailabilities");

            migrationBuilder.DropTable(
                name: "GuideBookings");

            migrationBuilder.DropTable(
                name: "GuideLanguages");

            migrationBuilder.DropTable(
                name: "GuideServiceAreas");

            migrationBuilder.DropTable(
                name: "GuideProfiles");
        }
    }
}
