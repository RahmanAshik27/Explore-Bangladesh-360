using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExploreBangladesh360.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddTourPlanner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TourPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    DestinationId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartingDistrictId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TravelerCount = table.Column<int>(type: "int", nullable: false),
                    BudgetLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TravelStyle = table.Column<int>(type: "int", nullable: false),
                    PreferredTransport = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourPlans", x => x.Id);
                    table.CheckConstraint("CK_TourPlan_BudgetLimit", "[BudgetLimit] >= 0");
                    table.CheckConstraint("CK_TourPlan_Dates", "[EndDate] >= [StartDate]");
                    table.CheckConstraint("CK_TourPlan_PreferredTransport", "[PreferredTransport] IN (1, 2, 3, 4, 5, 6, 7, 8)");
                    table.CheckConstraint("CK_TourPlan_Status", "[Status] IN (1, 2, 3, 4)");
                    table.CheckConstraint("CK_TourPlan_TravelerCount", "[TravelerCount] > 0");
                    table.CheckConstraint("CK_TourPlan_TravelStyle", "[TravelStyle] IN (1, 2, 3)");
                    table.ForeignKey(
                        name: "FK_TourPlans_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TourPlans_Destinations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TourPlans_Districts_StartingDistrictId",
                        column: x => x.StartingDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransportRoutes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FromDistrictId = table.Column<int>(type: "int", nullable: false),
                    ToDistrictId = table.Column<int>(type: "int", nullable: false),
                    DestinationId = table.Column<int>(type: "int", nullable: true),
                    DeparturePoint = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ArrivalPoint = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TransportType = table.Column<int>(type: "int", nullable: false),
                    OperatorName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ServiceClass = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DistanceKm = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    EstimatedDurationMinutes = table.Column<int>(type: "int", nullable: true),
                    MinFare = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxFare = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FareBasis = table.Column<int>(type: "int", nullable: false),
                    ScheduleNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SourceUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastVerifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportRoutes", x => x.Id);
                    table.CheckConstraint("CK_TransportRoute_Distance", "[DistanceKm] > 0");
                    table.CheckConstraint("CK_TransportRoute_Duration", "[EstimatedDurationMinutes] > 0");
                    table.CheckConstraint("CK_TransportRoute_FareBasis", "[FareBasis] IN (1, 2)");
                    table.CheckConstraint("CK_TransportRoute_FareRange", "[MaxFare] >= [MinFare]");
                    table.CheckConstraint("CK_TransportRoute_MaxFare", "[MaxFare] >= 0");
                    table.CheckConstraint("CK_TransportRoute_MinFare", "[MinFare] >= 0");
                    table.CheckConstraint("CK_TransportRoute_TransportType", "[TransportType] IN (1, 2, 3, 4, 5, 6, 7, 8)");
                    table.ForeignKey(
                        name: "FK_TransportRoutes_Destinations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransportRoutes_Districts_FromDistrictId",
                        column: x => x.FromDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransportRoutes_Districts_ToDistrictId",
                        column: x => x.ToDistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItineraryActivities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TourPlanId = table.Column<int>(type: "int", nullable: false),
                    DestinationId = table.Column<int>(type: "int", nullable: true),
                    DayNumber = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActivityType = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    TransportRouteId = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItineraryActivities", x => x.Id);
                    table.UniqueConstraint("AK_ItineraryActivities_Id_TourPlanId", x => new { x.Id, x.TourPlanId });
                    table.CheckConstraint("CK_ItineraryActivity_ActivityType", "[ActivityType] IN (1, 2, 3, 4, 5, 6, 7, 8)");
                    table.CheckConstraint("CK_ItineraryActivity_DayNumber", "[DayNumber] >= 1");
                    table.CheckConstraint("CK_ItineraryActivity_SortOrder", "[SortOrder] >= 0");
                    table.CheckConstraint("CK_ItineraryActivity_Time", "[EndTime] >= [StartTime]");
                    table.ForeignKey(
                        name: "FK_ItineraryActivities_Destinations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItineraryActivities_TourPlans_TourPlanId",
                        column: x => x.TourPlanId,
                        principalTable: "TourPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItineraryActivities_TransportRoutes_TransportRouteId",
                        column: x => x.TransportRouteId,
                        principalTable: "TransportRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BudgetItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TourPlanId = table.Column<int>(type: "int", nullable: false),
                    ItineraryActivityId = table.Column<int>(type: "int", nullable: true),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    EstimatedUnitCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ActualTotalCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetItems", x => x.Id);
                    table.CheckConstraint("CK_BudgetItem_ActualTotalCost", "[ActualTotalCost] >= 0");
                    table.CheckConstraint("CK_BudgetItem_Category", "[Category] IN (1, 2, 3, 4, 5, 6, 7, 8, 9)");
                    table.CheckConstraint("CK_BudgetItem_EstimatedUnitCost", "[EstimatedUnitCost] >= 0");
                    table.CheckConstraint("CK_BudgetItem_Quantity", "[Quantity] >= 1");
                    table.ForeignKey(
                        name: "FK_BudgetItems_ItineraryActivities_ItineraryActivityId_TourPlanId",
                        columns: x => new { x.ItineraryActivityId, x.TourPlanId },
                        principalTable: "ItineraryActivities",
                        principalColumns: new[] { "Id", "TourPlanId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BudgetItems_TourPlans_TourPlanId",
                        column: x => x.TourPlanId,
                        principalTable: "TourPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BudgetItems_ItineraryActivityId_TourPlanId",
                table: "BudgetItems",
                columns: new[] { "ItineraryActivityId", "TourPlanId" });

            migrationBuilder.CreateIndex(
                name: "IX_BudgetItems_TourPlanId_Category",
                table: "BudgetItems",
                columns: new[] { "TourPlanId", "Category" });

            migrationBuilder.CreateIndex(
                name: "IX_ItineraryActivities_DestinationId",
                table: "ItineraryActivities",
                column: "DestinationId");

            migrationBuilder.CreateIndex(
                name: "IX_ItineraryActivities_TourPlanId_DayNumber_SortOrder",
                table: "ItineraryActivities",
                columns: new[] { "TourPlanId", "DayNumber", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ItineraryActivities_TransportRouteId",
                table: "ItineraryActivities",
                column: "TransportRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_TourPlans_DestinationId_StartDate",
                table: "TourPlans",
                columns: new[] { "DestinationId", "StartDate" });

            migrationBuilder.CreateIndex(
                name: "IX_TourPlans_StartingDistrictId",
                table: "TourPlans",
                column: "StartingDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_TourPlans_UserId_Status",
                table: "TourPlans",
                columns: new[] { "UserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_TransportRoutes_DestinationId_IsActive",
                table: "TransportRoutes",
                columns: new[] { "DestinationId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_TransportRoutes_FromDistrictId_ToDistrictId_TransportType_IsActive",
                table: "TransportRoutes",
                columns: new[] { "FromDistrictId", "ToDistrictId", "TransportType", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_TransportRoutes_ToDistrictId",
                table: "TransportRoutes",
                column: "ToDistrictId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BudgetItems");

            migrationBuilder.DropTable(
                name: "ItineraryActivities");

            migrationBuilder.DropTable(
                name: "TourPlans");

            migrationBuilder.DropTable(
                name: "TransportRoutes");
        }
    }
}
