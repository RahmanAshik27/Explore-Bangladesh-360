# Explore Bangladesh 360
## Individual Development Guide — Adib

**Assigned Module:** Tour Guide Marketplace  
**Target Contribution:** 25%  
**Team Lead:** Ashik  
**Group:** 08 | Section B

---

## 1. Module Objective

Develop a complete Tour Guide Marketplace where:

- Tourists can discover registered tour guides.
- Users can apply to become tour guides.
- Administrators can review guide applications.
- Approved guides can manage their profiles.
- Guides can manage service areas and availability.
- Tourists can request guide bookings.
- Guides can manage booking requests.

This document describes the assigned development work.
The features are not yet implemented.

## 2. GitHub Repository Setup

Repository:

https://github.com/RahmanAshik27/Explore-Bangladesh-360

Accept the collaborator invitation first.

Open Visual Studio Developer PowerShell.

```powershell
git clone https://github.com/RahmanAshik27/Explore-Bangladesh-360.git

cd Explore-Bangladesh-360

git fetch origin

git switch feature/adib-guide-marketplace

git pull origin feature/adib-guide-marketplace

git merge origin/develop
```

Always work on:

feature/adib-guide-marketplace

Do not push directly to main or develop.

## 3. Project Setup

Follow these documents:

- [Team Setup Guide](../TEAM_SETUP.md)
- [Database Guide](../DATABASE_GUIDE.md)

Open backend/backend.slnx in Visual Studio.

From the backend folder, run:

```powershell
dotnet restore backend.slnx
dotnet tool restore
dotnet build backend.slnx
```

Configure database and JWT settings using User Secrets.

Use a local database for module development and migrations.

Apply the existing initial migration locally before running
the API for the first time.

## 4. Existing Common Foundation

The team lead has prepared:

- ASP.NET Core Web API
- Three-tier architecture
- ApplicationDbContext
- ASP.NET Core Identity
- JWT authentication
- Role-based authorization
- Common geographic and destination models
- Generic repository
- Pagination request and response classes
- Pagination helper
- AutoMapper registration
- Initial database migration

Reuse these components.

Do not create another DbContext, authentication system,
generic repository or pagination system.

## 5. Assigned Database Models

Create the following models inside:

ExploreBangladesh360.DAL/Model/

### 5.1 GuideProfile.cs

Fields:

| Field | Type |
|---|---|
| Id | int |
| UserId | string |
| DistrictId | int |
| DisplayName | string |
| ProfileImageUrl | string? |
| Bio | string |
| ExperienceYears | int |
| Specializations | string? |
| CertificationDetails | string? |
| DailyRate | decimal |
| HourlyRate | decimal? |
| MaxGroupSize | int |
| ProvidesCustomTours | bool |
| ProvidesAdventureTours | bool |
| VerificationStatus | VerificationStatus |
| VerifiedAt | DateTime? |
| VerifiedByUserId | string? |
| IsPublished | bool |
| IsActive | bool |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Relationships:

- ApplicationUser to GuideProfile: One-to-One
- District to GuideProfile: One-to-Many
- GuideProfile to GuideBooking: One-to-Many

UserId must be unique.

HourlyRate is reserved for future functionality.
Current bookings use DailyRate.

### 5.2 GuideApplication.cs

Fields:

| Field | Type |
|---|---|
| Id | int |
| UserId | string |
| DistrictId | int |
| FullName | string |
| Phone | string |
| Email | string |
| Address | string |
| ExperienceYears | int |
| Skills | string |
| Languages | string |
| Motivation | string |
| CertificationDetails | string? |
| Status | ApplicationStatus |
| ReviewedByUserId | string? |
| ReviewNotes | string? |
| SubmittedAt | DateTime |
| ReviewedAt | DateTime? |
| UpdatedAt | DateTime? |

Relationships:

- ApplicationUser to GuideApplication: One-to-Many
- District to GuideApplication: One-to-Many
- ReviewedByUserId references an administrator user.

A user cannot have multiple active applications.

### 5.3 GuideBooking.cs

Fields:

| Field | Type |
|---|---|
| Id | int |
| BookingReference | string |
| GuideProfileId | int |
| UserId | string |
| DestinationId | int? |
| TourPlanId | int? |
| ServiceDistrictId | int |
| StartDate | DateOnly |
| EndDate | DateOnly |
| TravelerCount | int |
| MeetingPoint | string? |
| SpecialRequests | string? |
| ContactName | string |
| ContactPhone | string |
| ContactEmail | string |
| DailyRate | decimal |
| TotalAmount | decimal |
| Currency | string |
| Status | BookingStatus |
| BookingDate | DateTime |
| ConfirmedAt | DateTime? |
| CancelledAt | DateTime? |
| CompletedAt | DateTime? |
| CancellationReason | string? |
| UpdatedAt | DateTime? |

Relationships:

- GuideProfile to GuideBooking: One-to-Many
- ApplicationUser to GuideBooking: One-to-Many
- Destination to GuideBooking: Optional relationship
- District to GuideBooking: One-to-Many
- TourPlan to GuideBooking: Optional future integration

BookingReference must be unique.

Important dependency:

TourPlan belongs to Mostafiz's module and is not yet available.

Keep TourPlanId nullable temporarily.
Do not create a duplicate TourPlan model.

Until integration is complete, reject non-null TourPlanId
values in booking requests.

Coordinate the final foreign key and ownership validation
with Mostafiz and the team lead.

### 5.4 GuideServiceArea.cs

| Field | Type |
|---|---|
| Id | int |
| GuideProfileId | int |
| DistrictId | int |
| IsPrimaryArea | bool |
| Notes | string? |

This model connects guides with multiple service districts.

Unique combination:

GuideProfileId + DistrictId

### 5.5 GuideLanguage.cs

| Field | Type |
|---|---|
| Id | int |
| GuideProfileId | int |
| LanguageCode | string |
| Proficiency | LanguageProficiency |
| IsNative | bool |

Example language codes:

- bn
- en
- hi
- ar

Unique combination:

GuideProfileId + LanguageCode

### 5.6 GuideAvailability.cs

| Field | Type |
|---|---|
| Id | int |
| GuideProfileId | int |
| AvailableDate | DateOnly |
| IsAvailable | bool |
| Notes | string? |
| UpdatedAt | DateTime? |

Unique combination:

GuideProfileId + AvailableDate

A date is available by default unless blocked by the guide
or occupied by a confirmed booking.

## 6. Enum Requirements

Reuse existing enums:

- VerificationStatus
- BookingStatus

Create inside DAL/Enums:

### ApplicationStatus.cs

- Pending = 1
- UnderReview = 2
- Approved = 3
- Rejected = 4
- Withdrawn = 5

### LanguageProficiency.cs

- Basic = 1
- Intermediate = 2
- Advanced = 3
- Fluent = 4

Do not duplicate existing shared enums.

## 7. Database Configuration

Create configuration classes inside DAL/Configurations:

- GuideProfileConfiguration.cs
- GuideApplicationConfiguration.cs
- GuideBookingConfiguration.cs
- GuideServiceAreaConfiguration.cs
- GuideLanguageConfiguration.cs
- GuideAvailabilityConfiguration.cs

Implement IEntityTypeConfiguration for each model.

Configure:

- Primary keys
- Foreign keys
- Unique indexes
- Required fields
- Appropriate maximum lengths
- Decimal precision
- Restrict or NoAction delete behavior

Use decimal(18,2) for monetary values.
Use UTC for system timestamps.

Add six DbSet properties to ApplicationDbContext.cs.

Existing assembly-based configuration registration will
discover the new configuration classes.

Do not remove existing DbSets or configurations.

## 8. DTO Development

Create DTOs inside BLL/DTOs/Guide/.

### Guide Profile DTOs

- GuideProfileDTO.cs
- UpdateGuideProfileDTO.cs
- GuideFilterDTO.cs

### Guide Application DTOs

- CreateGuideApplicationDTO.cs
- GuideApplicationDTO.cs
- ReviewGuideApplicationDTO.cs

### Guide Booking DTOs

- CreateGuideBookingDTO.cs
- GuideBookingDTO.cs
- UpdateGuideBookingStatusDTO.cs

### Supporting DTOs

- GuideServiceAreaDTO.cs
- GuideLanguageDTO.cs
- GuideAvailabilityDTO.cs
- UpdateGuideAvailabilityDTO.cs

Use Data Annotations for input validation.

Do not expose ApplicationUser entities, password hashes,
security stamps or private application information.

Public guide DTOs must not contain private contact details.

GuideFilterDTO should inherit PaginationRequest.

## 9. AutoMapper

Create:

BLL/Mapper/GuideMappingProfile.cs

Inherit AutoMapper.Profile.

Configure mappings between the guide entities and DTOs.

The existing AddAutoMapper registration scans the BLL assembly.

Do not allow input mappings to overwrite:

- Id
- UserId
- VerificationStatus
- BookingStatus
- BookingReference
- Server-calculated prices
- Administrative review fields

Assign protected fields inside the service layer.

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

Create specialized repositories when required:

DAL/Interfaces/IGuideBookingRepository.cs
DAL/Repositories/GuideBookingRepository.cs

Use specialized database operations for atomic booking
confirmation and application approval.

Register additional repositories in DAL/DependencyInjection.cs.

Do not access ApplicationDbContext directly from controllers.

## 11. Business Logic Layer

Create interfaces:

BLL/Interfaces/IGuideService.cs
BLL/Interfaces/IGuideApplicationService.cs
BLL/Interfaces/IGuideBookingService.cs
BLL/Interfaces/IGuideAvailabilityService.cs

Create implementations:

BLL/Services/GuideService.cs
BLL/Services/GuideApplicationService.cs
BLL/Services/GuideBookingService.cs
BLL/Services/GuideAvailabilityService.cs

Register services using AddScoped in:

BLL/DependencyInjection.cs

Preserve existing authentication and AutoMapper registration.

Use the current authenticated user ID for ownership checks.
Never trust a user ID supplied in a booking request.

## 12. API Controllers

Create API Controller - Empty files inside API/Controllers:

- GuidesController.cs
- GuideApplicationsController.cs
- GuideBookingsController.cs
- GuideAvailabilityController.cs

Use attribute routing and dependency injection.

Controllers should call BLL services rather than directly
performing database operations.

## 13. Proposed API Endpoints

### Guide Discovery

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/guides | Public |
| GET | /api/guides/{id} | Public |
| GET | /api/guides/me | Guide |
| PUT | /api/guides/me | Guide |

### Guide Applications

| Method | Endpoint | Access |
|---|---|---|
| POST | /api/guideapplications | Tourist |
| GET | /api/guideapplications/me | Applicant |
| GET | /api/guideapplications | Admin |
| PUT | /api/guideapplications/{id}/approve | Admin |
| PUT | /api/guideapplications/{id}/reject | Admin |

### Guide Bookings

| Method | Endpoint | Access |
|---|---|---|
| POST | /api/guidebookings | Tourist |
| GET | /api/guidebookings/me | Tourist or Guide |
| GET | /api/guidebookings/{id} | Owner or Admin |
| PUT | /api/guidebookings/{id}/confirm | Assigned Guide |
| PUT | /api/guidebookings/{id}/reject | Assigned Guide |
| PUT | /api/guidebookings/{id}/cancel | Authorized Owner |
| PUT | /api/guidebookings/{id}/complete | Assigned Guide |

### Guide Availability

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/guides/{id}/availability | Public |
| PUT | /api/guideavailability | Guide |

These are proposed endpoint contracts.
Coordinate any changes before integration.

## 14. Authentication and Authorization

Reuse the existing roles:

- Admin
- Tourist
- TourCompany
- Guide

Public registration creates a Tourist account.

A user cannot assign the Guide or Admin role to themselves.

When an administrator approves an application:

1. Validate the application status.
2. Approve the application.
3. Assign the Guide role using UserManager.
4. Create a draft GuideProfile.
5. Record administrator ID and review time.

Approval must be atomic to prevent inconsistent
application, profile and role data.

After role assignment, the user must log in again
to obtain an updated JWT.

Use Authorize attributes and service-level ownership checks.

The positive Admin access test and secure Admin provisioning
are pending in the common foundation.

Coordinate Admin-dependent testing with the team lead.

## 15. Filtering and Pagination

Example:

GET /api/guides?page=1&pageSize=10

Additional proposed filters:

- districtId
- search
- minDailyRate
- maxDailyRate
- minExperienceYears
- languageCode

Public listing must return only approved,
active and published guides.

Use the common PaginationRequest,
PagedResult and PaginationHelper classes.

Apply a consistent OrderBy before pagination.

Return the common response format:

- items
- totalCount
- page
- pageSize
- totalPages
- hasPreviousPage
- hasNextPage

## 16. Booking Business Rules

The booking price is calculated by the server.

TotalDays = EndDate - StartDate + 1

TotalAmount = TotalDays * DailyRate

Example:

DailyRate = 2000 BDT
TotalDays = 3

TotalAmount = 6000 BDT

The guide rate is per group per day, not per traveler.

Rules:

- EndDate cannot precede StartDate.
- New bookings cannot start in the past.
- TravelerCount must be positive.
- TravelerCount cannot exceed MaxGroupSize.
- Guide must be approved, active and published.
- Guide must serve the selected district.
- Confirmed bookings cannot overlap.
- Blocked availability dates cannot be confirmed.
- DailyRate and TotalAmount are stored as price snapshots.
- Currency is BDT.
- Booking history must be preserved.

Booking lifecycle:

Pending -> Confirmed / Rejected / Cancelled

Confirmed -> Completed / Cancelled

Do not implement real payment processing in this phase.

Booking confirmation and availability changes must use
transactional concurrency protection to prevent double booking.

## 17. Local Database Migration

Confirm that DefaultConnection points to your local database.

From backend:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"

dotnet ef dbcontext info --project ExploreBangladesh360.DAL --startup-project ExploreBangladesh360.API --context ApplicationDbContext
```

Create an experimental local migration:

```powershell
dotnet ef migrations add GuideMarketplaceLocal --project ExploreBangladesh360.DAL --startup-project ExploreBangladesh360.API --context ApplicationDbContext --output-dir Migrations
```

Apply locally:

```powershell
dotnet ef database update --project ExploreBangladesh360.DAL --startup-project ExploreBangladesh360.API --context ApplicationDbContext
```

Never apply this migration to the shared database.

Coordinate migration files and model snapshots before
committing or merging them into develop.

The team lead will manage the final integrated migration.

## 18. Postman Testing

Create a folder inside the project collection:

04 - Guide Marketplace

Use the actual API listening URL as baseUrl.

Keep separate local tokens for Tourist, Guide and Admin.

### Example Guide Application Request

POST /api/guideapplications

Authorization: Tourist Bearer Token

```json
{
  "districtId": 1,
  "fullName": "Demo Guide",
  "phone": "01700000000",
  "email": "guide@example.com",
  "address": "Dhaka",
  "experienceYears": 3,
  "skills": "Local tourism and sightseeing",
  "languages": "Bangla, English",
  "motivation": "Help tourists explore Bangladesh"
}
```

### Example Booking Request

POST /api/guidebookings

Authorization: Tourist Bearer Token

```json
{
  "guideProfileId": 1,
  "serviceDistrictId": 1,
  "startDate": "2027-01-10",
  "endDate": "2027-01-12",
  "travelerCount": 4,
  "contactName": "Demo Tourist",
  "contactPhone": "01700000000",
  "contactEmail": "tourist@example.com",
  "meetingPoint": "District town"
}
```

These are sample request contracts.

Replace IDs with existing local database records.
Use future dates when testing.

### Required Test Cases

- Guide application submission
- Duplicate active application rejection
- Admin application approval
- Unauthorized approval rejection
- Guide profile update
- Public guide listing
- Filtering and pagination
- Guide availability update
- Booking creation
- Invalid date rejection
- Group capacity validation
- Booking confirmation
- Overlapping booking rejection
- Booking cancellation
- Unauthorized booking access rejection

Expected HTTP status codes:

- 200: Successful request
- 201: Resource created
- 400: Invalid request
- 401: Missing or invalid authentication
- 403: Insufficient permission
- 404: Resource not found
- 409: Business or concurrency conflict

Export the sanitized Postman collection.

Remove active tokens, real passwords and private information
before sharing or committing it.

## 19. Development Priority

### Priority 0 — Mandatory

- GuideProfile
- GuideApplication
- GuideBooking
- DTOs and AutoMapper
- Authentication and authorization
- Guide discovery and pagination
- Application approval workflow
- Booking lifecycle
- Postman tests

### Priority 1 — Supporting Features

- GuideServiceArea
- GuideLanguage
- GuideAvailability
- Advanced filtering

Availability and service-area validation must be integrated
before the complete booking workflow is considered ready.

### Priority 2 — Future Features

- Hourly booking
- Reviews and ratings
- Payment integration
- Advanced analytics

Finish Priority 0 first.
Complete Priority 1 before final module integration.

## 20. GitHub Contribution Workflow

Suggested milestone commits:

1. Add guide models and enums
2. Configure guide entity relationships
3. Implement guide DTOs and mapping
4. Implement guide application services
5. Implement guide booking services
6. Add guide API controllers
7. Add availability and pagination
8. Add Postman tests and documentation

Before committing:

```powershell
git status
git diff
git add .
git diff --cached
git commit -m "Describe the completed guide feature"
git push origin feature/adib-guide-marketplace
```

Commit only work that you have implemented,
reviewed or meaningfully tested.

Create a pull request to develop after completing the module.

Report actual contributions and unresolved issues honestly.

## 21. Final Completion Checklist

- [ ] Repository access confirmed
- [ ] Feature branch synchronized
- [ ] Project builds and runs
- [ ] Local database configured
- [ ] Six assigned models implemented
- [ ] Entity relationships configured
- [ ] DTO validation implemented
- [ ] AutoMapper mappings tested
- [ ] Repository operations implemented
- [ ] Business services implemented
- [ ] API controllers implemented
- [ ] Authentication and authorization tested
- [ ] Filtering and pagination tested
- [ ] Application workflow tested
- [ ] Booking workflow tested
- [ ] Availability and concurrency tested
- [ ] Postman collection exported
- [ ] No secrets committed
- [ ] Feature branch pushed
- [ ] Pull request submitted
- [ ] Shared database integration coordinated

## 22. Team Communication

Inform the team lead when:

- Initial setup is successful.
- Models and relationships are complete.
- Database migration is ready for review.
- First API works successfully.
- Authentication or integration issues occur.
- The module is ready for merging.

Do not wait until the final deadline to report blockers.

---

Explore Bangladesh 360
One Country. Endless Experiences.
