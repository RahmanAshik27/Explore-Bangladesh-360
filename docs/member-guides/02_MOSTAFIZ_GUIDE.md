# Explore Bangladesh 360
## Individual Development Guide — Mostafiz

**Assigned Module:** Smart Tour Planner  
**Supporting Modules:** Transportation and Budget Management  
**Target Contribution:** 25%  
**Team Lead:** Ashik  
**Group:** 08 | Section B

---

## 1. Module Objective

Develop a smart tour planning system where tourists can:

- Create personalized tour plans.
- Select destinations and travel dates.
- Create day-wise travel itineraries.
- Explore transportation options.
- Estimate transportation costs.
- Manage estimated and actual travel expenses.
- Track tour budgets and progress.

This document describes planned development work,
not completed implementation.

## 2. GitHub Repository Setup

Repository:

https://github.com/RahmanAshik27/Explore-Bangladesh-360

Accept the GitHub collaborator invitation.

Open Visual Studio Developer PowerShell.

```powershell
git clone https://github.com/RahmanAshik27/Explore-Bangladesh-360.git

cd Explore-Bangladesh-360

git fetch origin

git switch feature/mostafiz-tour-planner

git pull origin feature/mostafiz-tour-planner

git merge origin/develop
```

Assigned branch:

feature/mostafiz-tour-planner

Do not push directly to main or develop.

## 3. Project Setup

Follow:

- [Team Setup Guide](../TEAM_SETUP.md)
- [Database Guide](../DATABASE_GUIDE.md)

Open backend/backend.slnx in Visual Studio.

Run from the backend folder:

```powershell
dotnet restore backend.slnx
dotnet tool restore
dotnet build backend.slnx
```

Configure database and JWT settings using User Secrets.

Use a local database for experimental development.

Apply the existing initial migration locally before
running the API for the first time.

## 4. Existing Common Foundation

Reuse the following components:

- Three-tier architecture
- ApplicationDbContext
- ApplicationUser
- Identity and JWT authentication
- Role-based authorization
- Division and District models
- Destination and DestinationCategory models
- Generic repository
- Pagination helper
- AutoMapper registration

Do not create duplicate common components.

## 5. Assigned Database Models

Create all models inside:

ExploreBangladesh360.DAL/Model/

### 5.1 TourPlan.cs

| Field | Type |
|---|---|
| Id | int |
| UserId | string |
| DestinationId | int |
| Title | string |
| Description | string? |
| StartingDistrictId | int |
| StartDate | DateOnly |
| EndDate | DateOnly |
| TravelerCount | int |
| BudgetLimit | decimal? |
| TravelStyle | TravelStyle |
| PreferredTransport | TransportType? |
| Status | TourPlanStatus |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Relationships:

- ApplicationUser to TourPlan: One-to-Many
- Destination to TourPlan: One-to-Many
- District to TourPlan: One-to-Many
- TourPlan to ItineraryActivity: One-to-Many
- TourPlan to BudgetItem: One-to-Many

Calculate TotalDays dynamically.

TotalDays = EndDate - StartDate + 1

Do not store unnecessary calculated values.

### 5.2 ItineraryActivity.cs

| Field | Type |
|---|---|
| Id | int |
| TourPlanId | int |
| DestinationId | int? |
| DayNumber | int |
| Title | string |
| Description | string? |
| ActivityType | ActivityType |
| Location | string? |
| StartTime | TimeOnly? |
| EndTime | TimeOnly? |
| TransportRouteId | int? |
| SortOrder | int |
| Notes | string? |
| IsCompleted | bool |

Relationships:

- TourPlan to ItineraryActivity: One-to-Many
- Destination to ItineraryActivity: Optional
- TransportRoute to ItineraryActivity: Optional

DayNumber must be within the tour duration.

EndTime cannot precede StartTime.

Split overnight activities into separate days.

Do not store activity costs directly in this model.
Use BudgetItem to prevent duplicate cost calculations.

### 5.3 TransportRoute.cs

| Field | Type |
|---|---|
| Id | int |
| FromDistrictId | int |
| ToDistrictId | int |
| DestinationId | int? |
| DeparturePoint | string? |
| ArrivalPoint | string? |
| TransportType | TransportType |
| OperatorName | string? |
| ServiceClass | string? |
| DistanceKm | decimal? |
| EstimatedDurationMinutes | int? |
| MinFare | decimal? |
| MaxFare | decimal? |
| FareBasis | FareBasis |
| ScheduleNotes | string? |
| BookingUrl | string? |
| SourceUrl | string? |
| LastVerifiedAt | DateTime? |
| IsActive | bool |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Relationships:

- District to TransportRoute: Origin district
- District to TransportRoute: Destination district
- Destination to TransportRoute: Optional
- TransportRoute to ItineraryActivity: One-to-Many

Configure the two district foreign keys separately.

BookingUrl should contain verified external booking links.

Do not implement real ticket purchasing in this phase.

Transport fares and schedules are estimates unless verified.

### 5.4 BudgetItem.cs

| Field | Type |
|---|---|
| Id | int |
| TourPlanId | int |
| ItineraryActivityId | int? |
| Category | BudgetCategory |
| Title | string |
| Quantity | int |
| EstimatedUnitCost | decimal |
| ActualTotalCost | decimal? |
| Notes | string? |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Relationships:

- TourPlan to BudgetItem: One-to-Many
- ItineraryActivity to BudgetItem: Optional

If an activity is linked, it must belong to the same TourPlan.

EstimatedTotal = Quantity * EstimatedUnitCost

Store all monetary values in BDT.

## 6. Existing Enums

The following enums already exist in DAL/Enums.

Reuse them without creating duplicates.

### TravelStyle

- Budget = 1
- Standard = 2
- Luxury = 3

### TourPlanStatus

- Draft = 1
- Planned = 2
- Completed = 3
- Cancelled = 4

### TransportType

- Bus = 1
- Train = 2
- Air = 3
- Car = 4
- Launch = 5
- Boat = 6
- Bike = 7
- Walking = 8

### FareBasis

- PerPerson = 1
- PerVehicle = 2

### ActivityType

- Sightseeing = 1
- Transportation = 2
- Food = 3
- Accommodation = 4
- Shopping = 5
- Adventure = 6
- Rest = 7
- Other = 8

### BudgetCategory

- Transportation = 1
- Accommodation = 2
- Food = 3
- EntryFee = 4
- Guide = 5
- Shopping = 6
- Activities = 7
- Emergency = 8
- Other = 9

## 7. Database Configuration

Create inside DAL/Configurations:

- TourPlanConfiguration.cs
- ItineraryActivityConfiguration.cs
- TransportRouteConfiguration.cs
- BudgetItemConfiguration.cs

Implement IEntityTypeConfiguration for each model.

Configure:

- Primary keys and foreign keys
- Required fields and maximum lengths
- Decimal precision
- Search indexes
- Restrict or NoAction delete behavior
- Appropriate database constraints

Use decimal(18,2) for monetary values.

Use UTC for system timestamps.

Add the four DbSets to ApplicationDbContext.cs:

- TourPlans
- ItineraryActivities
- TransportRoutes
- BudgetItems

Preserve all existing DbSets.

The existing assembly-based configuration registration
will discover the new configuration classes.

## 8. DTO Development

Create DTOs inside BLL/DTOs/TourPlanner/.

### Tour Plan DTOs

- CreateTourPlanDTO.cs
- UpdateTourPlanDTO.cs
- TourPlanDTO.cs
- TourPlanFilterDTO.cs

### Itinerary DTOs

- CreateItineraryActivityDTO.cs
- UpdateItineraryActivityDTO.cs
- ItineraryActivityDTO.cs

### Transportation DTOs

- CreateTransportRouteDTO.cs
- UpdateTransportRouteDTO.cs
- TransportRouteDTO.cs
- TransportRouteFilterDTO.cs

### Budget DTOs

- CreateBudgetItemDTO.cs
- UpdateBudgetItemDTO.cs
- BudgetItemDTO.cs
- BudgetSummaryDTO.cs

Use Data Annotations for validation.

Filter DTOs should inherit PaginationRequest.

Never expose sensitive ApplicationUser properties.

## 9. AutoMapper

Create:

BLL/Mapper/TourPlannerMappingProfile.cs

Inherit AutoMapper.Profile.

Configure entity-to-DTO and appropriate input mappings.

The existing AutoMapper registration scans the BLL assembly.

Do not allow input mappings to overwrite:

- Primary keys
- UserId
- Server-controlled status
- Calculated values
- CreatedAt and UpdatedAt

Assign protected values inside the service layer.

## 10. Repository Layer

Reuse:

DAL/Interfaces/IGenericRepository.cs
DAL/Repositories/GenericRepository.cs

Available methods:

- Query()
- GetAllAsync()
- GetByIdAsync(id)
- FindAsync(predicate)
- ExistsAsync(predicate)
- AddAsync(entity)
- Update(entity)
- Delete(entity)
- SaveChangesAsync()

Create specialized repositories if complex queries
or transactional operations require them.

Register additional repositories in DAL/DependencyInjection.cs.

## 11. Business Logic Layer

Create interfaces inside BLL/Interfaces:

- ITourPlanService.cs
- IItineraryService.cs
- ITransportRouteService.cs
- IBudgetService.cs

Create implementations inside BLL/Services:

- TourPlanService.cs
- ItineraryService.cs
- TransportRouteService.cs
- BudgetService.cs

Register services using AddScoped in:

BLL/DependencyInjection.cs

Preserve existing service registrations.

All personal tour plans, itinerary activities and
budget items must be protected by ownership validation.

Use the authenticated user ID from JWT claims.

Do not trust a UserId supplied by the client.

## 12. API Controllers

Create API Controller - Empty files inside API/Controllers:

- TourPlansController.cs
- ItineraryController.cs
- TransportRoutesController.cs
- BudgetController.cs

Use dependency injection and attribute routing.

Controllers must call BLL services.

Do not access ApplicationDbContext directly.

## 13. Proposed API Endpoints

### Tour Plan Management

| Method | Endpoint | Access |
|---|---|---|
| POST | /api/tourplans | Tourist |
| GET | /api/tourplans/me | Tourist |
| GET | /api/tourplans/{id} | Owner |
| PUT | /api/tourplans/{id} | Owner |
| DELETE | /api/tourplans/{id} | Owner |
| PUT | /api/tourplans/{id}/status | Owner |

### Itinerary Management

| Method | Endpoint | Access |
|---|---|---|
| POST | /api/tourplans/{id}/activities | Owner |
| GET | /api/tourplans/{id}/activities | Owner |
| PUT | /api/itinerary/{id} | Owner |
| DELETE | /api/itinerary/{id} | Owner |
| PUT | /api/itinerary/{id}/complete | Owner |

### Transportation Management

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/transportroutes | Public |
| GET | /api/transportroutes/{id} | Public |
| POST | /api/transportroutes | Admin |
| PUT | /api/transportroutes/{id} | Admin |
| DELETE | /api/transportroutes/{id} | Admin |

### Budget Management

| Method | Endpoint | Access |
|---|---|---|
| POST | /api/tourplans/{id}/budget | Owner |
| GET | /api/tourplans/{id}/budget | Owner |
| GET | /api/tourplans/{id}/budget/summary | Owner |
| PUT | /api/budget/{id} | Owner |
| DELETE | /api/budget/{id} | Owner |

These endpoint contracts are proposed.

Coordinate route changes with the team lead.

## 14. Tour Planning Business Rules

- EndDate must not precede StartDate.
- New tour plans must use valid travel dates.
- TravelerCount must be positive.
- BudgetLimit cannot be negative.
- Destination and starting district must exist.
- Users can access only their own personal tour plans.
- Activities must belong to the correct tour plan.
- Activity DayNumber must be within TotalDays.
- Activities should be sorted by day and SortOrder.
- Tour duration changes must not invalidate activities.
- Preserve completed and linked booking history.
- Hard deletion should be restricted to unlinked draft plans.
- Use cancellation for plans that must retain history.

Suggested lifecycle:

Draft -> Planned -> Completed

Draft or Planned -> Cancelled

## 15. Transportation Business Rules

- Origin and destination districts must exist.
- Fare values cannot be negative.
- MaxFare must be greater than or equal to MinFare.
- Distance and duration must be positive when supplied.
- Public listings return active routes only.
- Routes referenced by activities should be deactivated
  rather than deleted.
- External booking links should be validated.
- Do not present estimated fares as guaranteed prices.

For PerPerson fare:

EstimatedFare = Fare * TravelerCount

For PerVehicle fare:

EstimatedFare = Fare * VehicleQuantity

Example:

Bus fare = 800 BDT per person
Travelers = 4

Estimated transportation cost = 3200 BDT

Return journeys should be calculated separately.

## 16. Budget Calculation

Calculate all totals in the service layer.

EstimatedItemTotal = Quantity * EstimatedUnitCost

TotalEstimatedBudget = Sum of EstimatedItemTotal

TotalRecordedActualCost = Sum of recorded ActualTotalCost

RemainingEstimatedBudget =
BudgetLimit - TotalEstimatedBudget

If BudgetLimit is null, remaining budget is not applicable.

Example:

| Category | Estimated Cost |
|---|---:|
| Transportation | 3200 BDT |
| Accommodation | 6000 BDT |
| Food | 3000 BDT |
| Entry Fees | 800 BDT |
| Guide | 2000 BDT |
| Total | 15000 BDT |

BudgetLimit = 20000 BDT

RemainingEstimatedBudget = 5000 BDT

Rules:

- Quantity must be at least 1.
- EstimatedUnitCost cannot be negative.
- ActualTotalCost cannot be negative.
- Unknown actual costs must remain null.
- Distinguish recorded actual expenses from unknown expenses.
- Do not count the same expense twice.
- Budget summaries must be calculated dynamically.

## 17. Filtering and Pagination

Example:

GET /api/transportroutes?page=1&pageSize=10

Additional filters:

- fromDistrictId
- toDistrictId
- destinationId
- transportType
- minFare
- maxFare

Tour plan filters:

- search
- status
- destinationId

Reuse:

- PaginationRequest
- PagedResult
- PaginationHelper

Apply a consistent OrderBy before pagination.

## 18. Authentication and Authorization

Reuse the existing JWT authentication system.

Roles:

- Admin
- Tourist
- TourCompany
- Guide

Tourists manage their own tour plans.

Administrators manage transportation route records.

Public users can discover active transportation routes.

Validate ownership at the service level.

Do not rely only on controller authorization attributes.

Secure Admin provisioning is pending in the common
foundation. Coordinate Admin testing with the team lead.

## 19. Cross-Module Integration

### Ashik's Destination Module

Reuse existing:

- Destination
- District
- Division

Do not duplicate geographic models.

### Adib's Guide Marketplace

GuideBooking will optionally reference TourPlan.

Coordinate the final relationship with Adib.

Validate that any linked TourPlan belongs to the
authenticated tourist.

Do not introduce duplicate TourPlan models.

### Sohid's Company Marketplace

Tour packages and personal tour plans remain separate.

Future integration may allow users to add package
information to their personal tour plans.

Do not create unnecessary cross-module dependencies
during the initial development phase.

## 20. Local Database Migration

Verify that DefaultConnection points to your local database.

Run from backend:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"

dotnet ef dbcontext info --project ExploreBangladesh360.DAL --startup-project ExploreBangladesh360.API --context ApplicationDbContext
```

Create a local experimental migration:

```powershell
dotnet ef migrations add TourPlannerLocal --project ExploreBangladesh360.DAL --startup-project ExploreBangladesh360.API --context ApplicationDbContext --output-dir Migrations
```

Apply locally:

```powershell
dotnet ef database update --project ExploreBangladesh360.DAL --startup-project ExploreBangladesh360.API --context ApplicationDbContext
```

Do not apply experimental migrations to the shared database.

Coordinate migration files and model snapshots with Ashik.

The team lead will review and apply integrated migrations.

## 21. Postman Testing

Create collection folder:

02 - Smart Tour Planner

Use the actual API listening URL as baseUrl.

### Example 1 — Create Tour Plan

POST /api/tourplans

Authorization: Tourist Bearer Token

```json
{
  "destinationId": 1,
  "title": "Three Days in Sajek",
  "description": "A short group tour",
  "startingDistrictId": 1,
  "startDate": "2027-01-10",
  "endDate": "2027-01-12",
  "travelerCount": 4,
  "budgetLimit": 20000,
  "travelStyle": 1,
  "preferredTransport": 1
}
```

### Example 2 — Add Itinerary Activity

POST /api/tourplans/1/activities

```json
{
  "dayNumber": 1,
  "title": "Visit local viewpoints",
  "activityType": 1,
  "location": "Sajek Valley",
  "startTime": "09:00:00",
  "endTime": "11:00:00",
  "sortOrder": 1
}
```

### Example 3 — Add Budget Item

POST /api/tourplans/1/budget

```json
{
  "category": 1,
  "title": "Bus Tickets",
  "quantity": 4,
  "estimatedUnitCost": 800
}
```

Expected estimated item total:

3200 BDT

Use valid existing IDs and future dates.

These JSON examples are proposed request contracts.

### Required Test Cases

- Create tour plan
- Retrieve own tour plans
- Update tour plan
- Invalid date rejection
- Unauthorized access rejection
- Another user's plan access rejection
- Add itinerary activity
- Invalid day number rejection
- Transportation route filtering
- Pagination
- Add budget item
- Budget calculation
- Update actual expenses
- Negative cost rejection
- Invalid activity-to-plan relationship rejection

Expected HTTP status codes:

- 200: Successful request
- 201: Resource created
- 400: Invalid request
- 401: Missing or invalid authentication
- 403: Insufficient permission
- 404: Resource not found
- 409: Business conflict

Export sanitized Postman requests.

Never export active tokens or private credentials.

## 22. Development Priority

### Priority 0 — Mandatory

- TourPlan model
- ItineraryActivity model
- TransportRoute model
- BudgetItem model
- Entity relationships
- DTO and AutoMapper
- Tour plan CRUD
- Day-wise itinerary
- Transportation filtering
- Budget calculation
- Authentication and authorization
- Pagination
- Postman testing

### Priority 1 — Improvements

- Tour progress tracking
- Actual expense tracking
- Advanced transportation filters
- Detailed budget summaries
- External ticket booking links

### Priority 2 — Future Features

- AI-generated tour recommendations
- Real-time ticket availability
- Live transportation tracking
- Automated route optimization

Do not delay mandatory academic requirements
for optional future features.

## 23. GitHub Contribution Workflow

Suggested milestone commits:

1. Add tour planner models
2. Configure entity relationships
3. Add DTOs and AutoMapper profiles
4. Implement tour plan services
5. Implement itinerary services
6. Implement transportation APIs
7. Implement budget calculation
8. Add controllers and Postman tests

Before committing:

```powershell
git status
git diff
git add .
git diff --cached
git commit -m "Describe the completed tour planner feature"
git push origin feature/mostafiz-tour-planner
```

Review staged files before committing.

Commit only work you have implemented,
reviewed or meaningfully tested.

Create a pull request to develop.

Coordinate shared file changes with the team lead.

## 24. Final Completion Checklist

- [ ] GitHub access confirmed
- [ ] Assigned feature branch synchronized
- [ ] Project builds and runs
- [ ] Local database configured
- [ ] Four models implemented
- [ ] Entity relationships configured
- [ ] DTO validation implemented
- [ ] AutoMapper mappings tested
- [ ] Repository operations implemented
- [ ] Business services implemented
- [ ] API controllers implemented
- [ ] Tour plan CRUD tested
- [ ] Itinerary management tested
- [ ] Transportation filtering tested
- [ ] Budget calculations verified
- [ ] Pagination tested
- [ ] Authentication and ownership tested
- [ ] Postman collection exported
- [ ] No secrets committed
- [ ] Feature branch pushed
- [ ] Pull request submitted
- [ ] Shared database integration coordinated

## 25. Team Communication

Inform the team lead when:

- Initial setup is successful.
- Models and relationships are complete.
- Local migration is ready.
- First API works.
- TourPlan integration is ready for Adib.
- Testing is complete.
- Integration blockers occur.

Report actual progress and contribution honestly.

---

Explore Bangladesh 360
One Country. Endless Experiences.
