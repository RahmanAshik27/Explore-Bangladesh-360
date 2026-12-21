using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExploreBangladesh360.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyMarketplace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TourCompanies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OwnerUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    RegistrationNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TradeLicenseNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EstablishedYear = table.Column<int>(type: "int", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    WebsiteUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FacebookUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CoverImageUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    VerificationStatus = table.Column<int>(type: "int", nullable: false),
                    VerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerifiedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourCompanies", x => x.Id);
                    table.CheckConstraint("CK_TourCompany_ActiveVerification", "[IsActive] = 0 OR [VerificationStatus] = 2");
                    table.CheckConstraint("CK_TourCompany_VerificationStatus", "[VerificationStatus] BETWEEN 1 AND 4");
                    table.ForeignKey(
                        name: "FK_TourCompanies_AspNetUsers_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TourCompanies_AspNetUsers_VerifiedByUserId",
                        column: x => x.VerifiedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TourCompanies_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TourPackages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TourCompanyId = table.Column<int>(type: "int", nullable: false),
                    DestinationId = table.Column<int>(type: "int", nullable: false),
                    StartingDistrictId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false),
                    PackageType = table.Column<int>(type: "int", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false),
                    DurationNights = table.Column<int>(type: "int", nullable: false),
                    PricePerPerson = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    MinTravelers = table.Column<int>(type: "int", nullable: false),
                    MaxTravelers = table.Column<int>(type: "int", nullable: false),
                    IncludesTransport = table.Column<bool>(type: "bit", nullable: false),
                    IncludesAccommodation = table.Column<bool>(type: "bit", nullable: false),
                    IncludesMeals = table.Column<bool>(type: "bit", nullable: false),
                    IncludesGuide = table.Column<bool>(type: "bit", nullable: false),
                    Inclusions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Exclusions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CancellationPolicy = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    TermsAndConditions = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: true),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourPackages", x => x.Id);
                    table.CheckConstraint("CK_TourPackage_Discount", "[DiscountPrice] IS NULL OR ([DiscountPrice] >= 0 AND [DiscountPrice] <= [PricePerPerson])");
                    table.CheckConstraint("CK_TourPackage_Duration", "[DurationDays] >= 1 AND [DurationNights] >= 0 AND [DurationNights] <= [DurationDays]");
                    table.CheckConstraint("CK_TourPackage_Price", "[PricePerPerson] >= 0");
                    table.CheckConstraint("CK_TourPackage_Publication", "[IsPublished] = 0 OR [IsActive] = 1");
                    table.CheckConstraint("CK_TourPackage_Travelers", "[MinTravelers] >= 1 AND [MaxTravelers] >= [MinTravelers]");
                    table.CheckConstraint("CK_TourPackage_Type", "[PackageType] BETWEEN 1 AND 6");
                    table.ForeignKey(
                        name: "FK_TourPackages_Destinations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TourPackages_Districts_StartingDistrictId",
                        column: x => x.StartingDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TourPackages_TourCompanies_TourCompanyId",
                        column: x => x.TourCompanyId,
                        principalTable: "TourCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackageDepartures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TourPackageId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TotalSeats = table.Column<int>(type: "int", nullable: false),
                    PriceOverride = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    BookingDeadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageDepartures", x => x.Id);
                    table.UniqueConstraint("AK_PackageDepartures_Id_TourPackageId", x => new { x.Id, x.TourPackageId });
                    table.CheckConstraint("CK_PackageDeparture_Dates", "[EndDate] >= [StartDate]");
                    table.CheckConstraint("CK_PackageDeparture_Deadline", "[BookingDeadline] IS NULL OR [BookingDeadline] < CAST([StartDate] AS datetime2)");
                    table.CheckConstraint("CK_PackageDeparture_Price", "[PriceOverride] IS NULL OR [PriceOverride] >= 0");
                    table.CheckConstraint("CK_PackageDeparture_Seats", "[TotalSeats] > 0");
                    table.CheckConstraint("CK_PackageDeparture_Status", "[Status] BETWEEN 1 AND 4");
                    table.ForeignKey(
                        name: "FK_PackageDepartures_TourPackages_TourPackageId",
                        column: x => x.TourPackageId,
                        principalTable: "TourPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackageItineraries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TourPackageId = table.Column<int>(type: "int", nullable: false),
                    DestinationId = table.Column<int>(type: "int", nullable: true),
                    DayNumber = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageItineraries", x => x.Id);
                    table.CheckConstraint("CK_PackageItinerary_Day", "[DayNumber] >= 1");
                    table.CheckConstraint("CK_PackageItinerary_Order", "[SortOrder] >= 0");
                    table.CheckConstraint("CK_PackageItinerary_Time", "[StartTime] IS NULL OR [EndTime] IS NULL OR [EndTime] >= [StartTime]");
                    table.ForeignKey(
                        name: "FK_PackageItineraries_Destinations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackageItineraries_TourPackages_TourPackageId",
                        column: x => x.TourPackageId,
                        principalTable: "TourPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackageMedia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TourPackageId = table.Column<int>(type: "int", nullable: false),
                    MediaUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    MediaType = table.Column<int>(type: "int", nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AltText = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Attribution = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    License = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsCover = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageMedia", x => x.Id);
                    table.CheckConstraint("CK_PackageMedia_Cover", "[IsCover] = 0 OR [MediaType] = 1");
                    table.CheckConstraint("CK_PackageMedia_Order", "[SortOrder] >= 0");
                    table.CheckConstraint("CK_PackageMedia_Type", "[MediaType] BETWEEN 1 AND 3");
                    table.ForeignKey(
                        name: "FK_PackageMedia_TourPackages_TourPackageId",
                        column: x => x.TourPackageId,
                        principalTable: "TourPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackageBookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingReference = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TourPackageId = table.Column<int>(type: "int", nullable: false),
                    PackageDepartureId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    TravelerCount = table.Column<int>(type: "int", nullable: false),
                    ContactName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ContactPhone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    SpecialRequests = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    BookingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConfirmedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageBookings", x => x.Id);
                    table.CheckConstraint("CK_PackageBooking_Currency", "[Currency] = 'BDT'");
                    table.CheckConstraint("CK_PackageBooking_Price", "[UnitPrice] >= 0 AND [TotalAmount] >= 0");
                    table.CheckConstraint("CK_PackageBooking_Status", "[Status] BETWEEN 1 AND 5");
                    table.CheckConstraint("CK_PackageBooking_Total", "[TotalAmount] = [UnitPrice] * [TravelerCount]");
                    table.CheckConstraint("CK_PackageBooking_Travelers", "[TravelerCount] > 0");
                    table.ForeignKey(
                        name: "FK_PackageBookings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackageBookings_PackageDepartures_PackageDepartureId_TourPackageId",
                        columns: x => new { x.PackageDepartureId, x.TourPackageId },
                        principalTable: "PackageDepartures",
                        principalColumns: new[] { "Id", "TourPackageId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackageBookings_TourPackages_TourPackageId",
                        column: x => x.TourPackageId,
                        principalTable: "TourPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PackageBookings_BookingReference",
                table: "PackageBookings",
                column: "BookingReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackageBookings_PackageDepartureId_Status",
                table: "PackageBookings",
                columns: new[] { "PackageDepartureId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PackageBookings_PackageDepartureId_TourPackageId",
                table: "PackageBookings",
                columns: new[] { "PackageDepartureId", "TourPackageId" });

            migrationBuilder.CreateIndex(
                name: "IX_PackageBookings_TourPackageId",
                table: "PackageBookings",
                column: "TourPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageBookings_UserId_Status",
                table: "PackageBookings",
                columns: new[] { "UserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PackageDepartures_TourPackageId_StartDate_Status",
                table: "PackageDepartures",
                columns: new[] { "TourPackageId", "StartDate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PackageItineraries_DestinationId",
                table: "PackageItineraries",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageItineraries_TourPackageId_DayNumber_SortOrder",
                table: "PackageItineraries",
                columns: new[] { "TourPackageId", "DayNumber", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_PackageMedia_TourPackageId",
                table: "PackageMedia",
                column: "TourPackageId",
                unique: true,
                filter: "[IsCover] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_PackageMedia_TourPackageId_SortOrder",
                table: "PackageMedia",
                columns: new[] { "TourPackageId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_TourCompanies_CompanyName",
                table: "TourCompanies",
                column: "CompanyName");

            migrationBuilder.CreateIndex(
                name: "IX_TourCompanies_DistrictId",
                table: "TourCompanies",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_TourCompanies_OwnerUserId",
                table: "TourCompanies",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TourCompanies_VerificationStatus_IsActive_DistrictId",
                table: "TourCompanies",
                columns: new[] { "VerificationStatus", "IsActive", "DistrictId" });

            migrationBuilder.CreateIndex(
                name: "IX_TourCompanies_VerifiedByUserId",
                table: "TourCompanies",
                column: "VerifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TourPackages_DestinationId",
                table: "TourPackages",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_TourPackages_IsPublished_IsActive_DestinationId",
                table: "TourPackages",
                columns: new[] { "IsPublished", "IsActive", "DestinationId" });

            migrationBuilder.CreateIndex(
                name: "IX_TourPackages_StartingDistrictId",
                table: "TourPackages",
                column: "StartingDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_TourPackages_Title",
                table: "TourPackages",
                column: "Title");

            migrationBuilder.CreateIndex(
                name: "IX_TourPackages_TourCompanyId",
                table: "TourPackages",
                column: "TourCompanyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PackageBookings");

            migrationBuilder.DropTable(
                name: "PackageItineraries");

            migrationBuilder.DropTable(
                name: "PackageMedia");

            migrationBuilder.DropTable(
                name: "PackageDepartures");

            migrationBuilder.DropTable(
                name: "TourPackages");

            migrationBuilder.DropTable(
                name: "TourCompanies");
        }
    }
}
