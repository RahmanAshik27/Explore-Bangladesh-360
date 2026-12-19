# Explore Bangladesh 360
## Individual Development Guide — Sohid

**Assigned Module:** Tour Company Marketplace  
**Target Contribution:** 25%  
**Team Lead:** Ashik  
**Group:** 08 | Section B

---

## 1. Module Objective

Develop a Tour Company Marketplace where:

- Users can apply to register tour companies.
- Administrators can verify registered companies.
- Approved companies can publish tour packages.
- Companies can manage package itineraries and media.
- Companies can schedule package departures.
- Tourists can discover and compare packages.
- Tourists can request package bookings.
- Companies can manage bookings and seat availability.

This document describes assigned development work,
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

git switch feature/sohid-company-marketplace

git pull origin feature/sohid-company-marketplace

git merge origin/develop
```

Assigned branch:

feature/sohid-company-marketplace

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

Reuse the existing:

- Three-tier architecture
- ApplicationDbContext
- ApplicationUser
- Identity and JWT authentication
- Role-based authorization
- Division and District models
- Destination models
- Generic repository
- Common pagination
- AutoMapper registration

Do not create duplicate common components.

## 5. Assigned Database Models

Create all models inside:

ExploreBangladesh360.DAL/Model/

### 5.1 TourCompany.cs

| Field | Type |
|---|---|
| Id | int |
| OwnerUserId | string |
| DistrictId | int |
| CompanyName | string |
| Description | string |
| RegistrationNumber | string? |
| TradeLicenseNumber | string? |
| EstablishedYear | int? |
| Email | string |
| Phone | string |
| Address | string |
| WebsiteUrl | string? |
| FacebookUrl | string? |
| LogoUrl | string? |
| CoverImageUrl | string? |
| VerificationStatus | VerificationStatus |
| VerifiedAt | DateTime? |
| VerifiedByUserId | string? |
| RejectionReason | string? |
| IsActive | bool |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Relationships:

- ApplicationUser to TourCompany: One-to-Many
- District to TourCompany: One-to-Many
- TourCompany to TourPackage: One-to-Many
- VerifiedByUserId references an administrator user.

New companies must begin with Pending verification.

Only administrators can approve company registration.

### 5.2 TourPackage.cs

| Field | Type |
|---|---|
| Id | int |
| TourCompanyId | int |
| DestinationId | int |
| StartingDistrictId | int |
| Title | string |
| ShortDescription | string? |
| Description | string |
| PackageType | PackageType |
| DurationDays | int |
| DurationNights | int |
| PricePerPerson | decimal |
| DiscountPrice | decimal? |
| MinTravelers | int |
| MaxTravelers | int |
| IncludesTransport | bool |
| IncludesAccommodation | bool |
| IncludesMeals | bool |
| IncludesGuide | bool |
| Inclusions | string? |
| Exclusions | string? |
| CancellationPolicy | string? |
| TermsAndConditions | string? |
| IsPublished | bool |
| IsFeatured | bool |
| IsActive | bool |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Relationships:

- TourCompany to TourPackage: One-to-Many
- Destination to TourPackage: One-to-Many
- District to TourPackage: One-to-Many
- TourPackage to PackageBooking: One-to-Many
- TourPackage to PackageItinerary: One-to-Many
- TourPackage to PackageMedia: One-to-Many
- TourPackage to PackageDeparture: One-to-Many

Packages must begin as unpublished drafts.

Only approved and active companies can publish packages.

### 5.3 PackageBooking.cs

| Field | Type |
|---|---|
| Id | int |
| BookingReference | string |
| TourPackageId | int |
| PackageDepartureId | int |
| UserId | string |
| TravelerCount | int |
| ContactName | string |
| ContactPhone | string |
| ContactEmail | string |
| SpecialRequests | string? |
| UnitPrice | decimal |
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

- TourPackage to PackageBooking: One-to-Many
- PackageDeparture to PackageBooking: One-to-Many
- ApplicationUser to PackageBooking: One-to-Many

BookingReference must be unique.

The selected departure must belong to the selected package.

Configure a composite foreign key where appropriate:

PackageDepartureId + TourPackageId

This must reference the matching departure and package.

Store booking prices as historical snapshots.

### 5.4 PackageItinerary.cs

| Field | Type |
|---|---|
| Id | int |
| TourPackageId | int |
| DestinationId | int? |
| DayNumber | int |
| Title | string |
| Description | string? |
| StartTime | TimeOnly? |
| EndTime | TimeOnly? |
| SortOrder | int |

Relationships:

- TourPackage to PackageItinerary: One-to-Many
- Destination to PackageItinerary: Optional

DayNumber must be within the package duration.

Sort itinerary activities by DayNumber and SortOrder.

### 5.5 PackageMedia.cs

| Field | Type |
|---|---|
| Id | int |
| TourPackageId | int |
| MediaUrl | string |
| MediaType | MediaType |
| Caption | string? |
| AltText | string? |
| Attribution | string? |
| License | string? |
| IsCover | bool |
| SortOrder | int |
| CreatedAt | DateTime |

Relationship:

- TourPackage to PackageMedia: One-to-Many

Each package can have multiple media records.

Allow a maximum of one cover image per package.

Only images can be selected as cover media.

Store media URLs rather than binary image files.

Use properly licensed images and record attribution.

### 5.6 PackageDeparture.cs

| Field | Type |
|---|---|
| Id | int |
| TourPackageId | int |
| StartDate | DateOnly |
| EndDate | DateOnly |
| TotalSeats | int |
| PriceOverride | decimal? |
| BookingDeadline | DateTime? |
| Status | DepartureStatus |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Relationships:

- TourPackage to PackageDeparture: One-to-Many
- PackageDeparture to PackageBooking: One-to-Many

A package can have multiple scheduled departures.

Calculate available seats from confirmed bookings.

Do not maintain an independent seat count that can
become inconsistent with booking records.

## 6. Enum Requirements

Reuse existing enums:

### VerificationStatus

- Pending = 1
- Approved = 2
- Rejected = 3
- Suspended = 4

### BookingStatus

- Pending = 1
- Confirmed = 2
- Rejected = 3
- Cancelled = 4
- Completed = 5

### MediaType

- Image = 1
- Video = 2
- Panorama360 = 3

Create the following new enums inside DAL/Enums.

### PackageType.cs

- Group = 1
- Private = 2
- Family = 3
- Adventure = 4
- Corporate = 5
- Educational = 6

### DepartureStatus.cs

- Scheduled = 1
- Closed = 2
- Cancelled = 3
- Completed = 4

Do not duplicate existing common enums.

## 7. Database Configuration

Create inside DAL/Configurations:

- TourCompanyConfiguration.cs
- TourPackageConfiguration.cs
- PackageBookingConfiguration.cs
- PackageItineraryConfiguration.cs
- PackageMediaConfiguration.cs
- PackageDepartureConfiguration.cs

Implement IEntityTypeConfiguration for each model.

Configure:

- Primary keys
- Foreign keys
- Required fields
- Appropriate maximum lengths
- Unique booking references
- Decimal precision
- Search indexes
- Cover image uniqueness
- Composite departure-package relationship
- Restrict or NoAction delete behavior

Use decimal(18,2) for monetary values.

Use UTC for system timestamps.

Add the following DbSets to ApplicationDbContext.cs:

- TourCompanies
- TourPackages
- PackageBookings
- PackageItineraries
- PackageMedia
- PackageDepartures

Preserve all existing DbSets and configurations.

The existing assembly-based configuration registration
will discover the new configuration classes.

## 8. DTO Development

Create DTOs inside BLL/DTOs/CompanyMarketplace/.

### Company DTOs

- CreateTourCompanyDTO.cs
- UpdateTourCompanyDTO.cs
- TourCompanyDTO.cs
- TourCompanyFilterDTO.cs
- ReviewTourCompanyDTO.cs

### Package DTOs

- CreateTourPackageDTO.cs
- UpdateTourPackageDTO.cs
- TourPackageDTO.cs
- TourPackageFilterDTO.cs

### Booking DTOs

- CreatePackageBookingDTO.cs
- PackageBookingDTO.cs
- UpdatePackageBookingStatusDTO.cs

### Supporting DTOs

- CreatePackageItineraryDTO.cs
- UpdatePackageItineraryDTO.cs
- PackageItineraryDTO.cs
- CreatePackageMediaDTO.cs
- PackageMediaDTO.cs
- CreatePackageDepartureDTO.cs
- UpdatePackageDepartureDTO.cs
- PackageDepartureDTO.cs

Use Data Annotations for validation.

Filter DTOs should inherit PaginationRequest.

Do not expose sensitive user information,
private registration documents or administrative data
through public DTOs.

## 9. AutoMapper

Create:

BLL/Mapper/CompanyMarketplaceMappingProfile.cs

Inherit AutoMapper.Profile.

Configure mappings between entities and DTOs.

The existing AutoMapper registration scans the BLL assembly.

Do not allow input mappings to overwrite:

- Primary keys
- OwnerUserId
- UserId
- VerificationStatus
- BookingStatus
- BookingReference
- Server-calculated prices
- Administrative review fields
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

Create specialized repositories where necessary:

DAL/Interfaces/IPackageBookingRepository.cs
DAL/Repositories/PackageBookingRepository.cs

Use specialized database operations for atomic
booking confirmation and seat availability checks.

Register additional repositories in:

DAL/DependencyInjection.cs

Do not access ApplicationDbContext directly
from API controllers.

## 11. Business Logic Layer

Create interfaces inside BLL/Interfaces:

- ITourCompanyService.cs
- ITourPackageService.cs
- IPackageBookingService.cs
- IPackageItineraryService.cs
- IPackageMediaService.cs
- IPackageDepartureService.cs

Create implementations inside BLL/Services:

- TourCompanyService.cs
- TourPackageService.cs
- PackageBookingService.cs
- PackageItineraryService.cs
- PackageMediaService.cs
- PackageDepartureService.cs

Register services using AddScoped in:

BLL/DependencyInjection.cs

Preserve existing service and AutoMapper registrations.

Use authenticated user claims for ownership validation.

Never trust a client-supplied OwnerUserId or UserId.

## 12. API Controllers

Create API Controller - Empty files inside API/Controllers:

- TourCompaniesController.cs
- TourPackagesController.cs
- PackageBookingsController.cs
- PackageItinerariesController.cs
- PackageMediaController.cs
- PackageDeparturesController.cs

Use dependency injection and attribute routing.

Controllers must call BLL services.

## 13. Proposed API Endpoints

### Tour Company Management

| Method | Endpoint | Access |
|---|---|---|
| POST | /api/tourcompanies | Tourist |
| GET | /api/tourcompanies | Public |
| GET | /api/tourcompanies/{id} | Public |
| GET | /api/tourcompanies/me | Owner |
| PUT | /api/tourcompanies/{id} | Owner |
| GET | /api/tourcompanies/pending | Admin |
| PUT | /api/tourcompanies/{id}/approve | Admin |
| PUT | /api/tourcompanies/{id}/reject | Admin |
| PUT | /api/tourcompanies/{id}/suspend | Admin |

### Tour Package Management

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/tourpackages | Public |
| GET | /api/tourpackages/{id} | Public |
| GET | /api/tourpackages/me | Company Owner |
| POST | /api/tourpackages | Company Owner |
| PUT | /api/tourpackages/{id} | Company Owner |
| DELETE | /api/tourpackages/{id} | Company Owner |
| PUT | /api/tourpackages/{id}/publish | Company Owner |
| PUT | /api/tourpackages/{id}/unpublish | Company Owner |

### Package Itinerary

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/tourpackages/{id}/itinerary | Public |
| POST | /api/tourpackages/{id}/itinerary | Company Owner |
| PUT | /api/packageitineraries/{id} | Company Owner |
| DELETE | /api/packageitineraries/{id} | Company Owner |

### Package Media

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/tourpackages/{id}/media | Public |
| POST | /api/tourpackages/{id}/media | Company Owner |
| PUT | /api/packagemedia/{id}/cover | Company Owner |
| DELETE | /api/packagemedia/{id} | Company Owner |

### Package Departures

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/tourpackages/{id}/departures | Public |
| POST | /api/tourpackages/{id}/departures | Company Owner |
| PUT | /api/packagedepartures/{id} | Company Owner |
| PUT | /api/packagedepartures/{id}/cancel | Company Owner |

### Package Bookings

| Method | Endpoint | Access |
|---|---|---|
| POST | /api/packagebookings | Tourist |
| GET | /api/packagebookings/me | Tourist |
| GET | /api/packagebookings/company | Company Owner |
| GET | /api/packagebookings/{id} | Authorized Owner or Admin |
| PUT | /api/packagebookings/{id}/confirm | Company Owner |
| PUT | /api/packagebookings/{id}/reject | Company Owner |
| PUT | /api/packagebookings/{id}/cancel | Authorized Owner |
| PUT | /api/packagebookings/{id}/complete | Company Owner |

These endpoint contracts are proposed.

Coordinate any changes with the team lead.

Public child-resource endpoints must not expose
unpublished packages or suspended companies.

## 14. Company Verification Rules

Public registration creates a Tourist account.

Company registration creates a Pending company record.

Administrator approval must:

1. Validate the current verification status.
2. Approve the company.
3. Assign the TourCompany role using UserManager.
4. Record the administrator ID.
5. Record the verification time.

Approval and role assignment must be atomic.

Users must log in again after role changes
to receive an updated JWT.

Rules:

- Users cannot approve their own companies.
- Users cannot assign administrative roles.
- Only approved and active companies can publish packages.
- Suspended companies cannot publish or accept new bookings.
- Existing booking history must remain available
  to authorized users.

Secure Admin provisioning is pending in the common
foundation. Coordinate Admin testing with the team lead.

## 15. Package Business Rules

- DurationDays must be at least 1.
- DurationNights must be between 0 and DurationDays.
- PricePerPerson cannot be negative.
- DiscountPrice cannot exceed PricePerPerson.
- DiscountPrice cannot be negative.
- MinTravelers must be at least 1.
- MaxTravelers must be greater than or equal to MinTravelers.
- Destination and starting district must exist.
- Only the company owner can modify its packages.
- Packages must satisfy publication requirements.
- Public listings must contain approved-company,
  active and published packages only.

Packages with booking history should be deactivated
or unpublished instead of permanently deleted.

## 16. Departure and Seat Management

Rules:

- EndDate cannot precede StartDate.
- Departure dates must match the package duration.
- TotalSeats must be positive.
- PriceOverride cannot be negative.
- BookingDeadline must be before the departure begins.
- New bookings require a valid scheduled departure.
- Do not reduce TotalSeats below confirmed reservations.

AvailableSeats =
TotalSeats - ConfirmedTravelerCount

Example:

TotalSeats = 30
ConfirmedTravelerCount = 18

AvailableSeats = 12

Pending bookings do not reserve seats.

Confirm bookings only when sufficient seats remain.

Use database transactions and appropriate concurrency
protection to prevent overbooking.

A simple availability check without concurrency
protection is not sufficient.

When cancelling a departure, coordinate the status
of affected bookings and preserve their history.

## 17. Booking Price Calculation

The server determines the effective unit price.

Price priority:

1. PackageDeparture.PriceOverride, when available.
2. TourPackage.DiscountPrice, when available.
3. TourPackage.PricePerPerson.

TotalAmount = UnitPrice * TravelerCount

Example:

PricePerPerson = 5000 BDT
DiscountPrice = 4500 BDT
TravelerCount = 4

TotalAmount = 18000 BDT

If PriceOverride is 4000 BDT:

TotalAmount = 16000 BDT

Store UnitPrice and TotalAmount as booking snapshots.

Currency must be BDT.

Never accept client-calculated booking totals.

## 18. Booking Lifecycle

Allowed transitions:

Pending -> Confirmed
Pending -> Rejected
Pending -> Cancelled

Confirmed -> Completed
Confirmed -> Cancelled

Rules:

- Validate the selected departure and package relationship.
- Validate traveler count against package limits.
- Validate seat availability during confirmation.
- Tourists can access only their own bookings.
- Companies can manage bookings for their own packages.
- Record timestamps for status changes.
- Preserve booking history.
- Reject invalid status transitions.
- Prevent unauthorized booking modifications.

Real payments, financial settlements and refunds
are outside the initial implementation scope.

## 19. Filtering and Pagination

Example:

GET /api/tourpackages?page=1&pageSize=10

Proposed package filters:

- search
- destinationId
- startingDistrictId
- companyId
- packageType
- minPrice
- maxPrice
- durationDays
- includesTransport
- includesAccommodation
- includesMeals
- includesGuide

Company filters:

- search
- districtId

Reuse:

- PaginationRequest
- PagedResult
- PaginationHelper

Apply a consistent OrderBy before pagination.

Document whether price filters use the base price
or the effective advertised price.

## 20. Authentication and Authorization

Reuse existing roles:

- Admin
- Tourist
- TourCompany
- Guide

Access rules:

- Public: Discover approved companies and published packages.
- Tourist: Register companies and request package bookings.
- TourCompany: Manage owned companies and packages.
- Admin: Review and verify companies.

Role authorization alone is not enough.

Every protected resource operation must also validate
ownership and relevant company verification status.

## 21. Cross-Module Integration

### Ashik's Destination Module

Reuse:

- Destination
- District
- Division

Do not duplicate geographic models.

### Mostafiz's Tour Planner

Tour packages and personal tour plans remain separate.

Future integration may allow tourists to add package
information to their personal tour plans.

### Adib's Guide Marketplace

Reuse shared VerificationStatus and BookingStatus enums.

Package bookings and guide bookings remain separate.

Do not create unnecessary dependencies between
the two marketplace modules.

## 22. Local Database Migration

Confirm that DefaultConnection points to your local database.

Run from backend:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"

dotnet ef dbcontext info --project ExploreBangladesh360.DAL --startup-project ExploreBangladesh360.API --context ApplicationDbContext
```

Create a local experimental migration:

```powershell
dotnet ef migrations add CompanyMarketplaceLocal --project ExploreBangladesh360.DAL --startup-project ExploreBangladesh360.API --context ApplicationDbContext --output-dir Migrations
```

Apply locally:

```powershell
dotnet ef database update --project ExploreBangladesh360.DAL --startup-project ExploreBangladesh360.API --context ApplicationDbContext
```

Do not apply experimental migrations to the shared database.

Coordinate migration files and model snapshots with Ashik.

The team lead will manage integrated migrations.

## 23. Postman Testing

Create a collection folder:

03 - Company Marketplace

Use the actual API listening URL as baseUrl.

Maintain separate local Tourist, TourCompany and Admin tokens.

### Example 1 — Register Tour Company

POST /api/tourcompanies

Authorization: Tourist Bearer Token

```json
{
  "districtId": 1,
  "companyName": "Demo Bangladesh Tours",
  "description": "Local tourism and group tour services",
  "registrationNumber": "DEMO-REG-001",
  "email": "company@example.com",
  "phone": "01700000000",
  "address": "Dhaka",
  "establishedYear": 2020
}
```

### Example 2 — Create Tour Package

POST /api/tourpackages

Authorization: TourCompany Bearer Token

```json
{
  "tourCompanyId": 1,
  "destinationId": 1,
  "startingDistrictId": 1,
  "title": "Three Days in Sajek",
  "description": "A group tour with transport and accommodation",
  "packageType": 1,
  "durationDays": 3,
  "durationNights": 2,
  "pricePerPerson": 5000,
  "discountPrice": 4500,
  "minTravelers": 2,
  "maxTravelers": 10,
  "includesTransport": true,
  "includesAccommodation": true,
  "includesMeals": false,
  "includesGuide": true
}
```

### Example 3 — Create Departure

POST /api/tourpackages/1/departures

Authorization: TourCompany Bearer Token

```json
{
  "startDate": "2027-01-10",
  "endDate": "2027-01-12",
  "totalSeats": 30
}
```

### Example 4 — Create Package Booking

POST /api/packagebookings

Authorization: Tourist Bearer Token

```json
{
  "tourPackageId": 1,
  "packageDepartureId": 1,
  "travelerCount": 4,
  "contactName": "Demo Tourist",
  "contactPhone": "01700000000",
  "contactEmail": "tourist@example.com"
}
```

Expected booking amount for the example package:

18000 BDT

Use existing database IDs and future travel dates.

These JSON examples are proposed request contracts.

### Required Test Cases

- Company registration
- Administrator approval
- Unauthorized approval rejection
- Company profile update
- Package creation
- Package publication
- Unauthorized package modification rejection
- Package search and filtering
- Pagination
- Itinerary management
- Package media management
- Departure creation
- Booking creation
- Server-side price calculation
- Invalid traveler count rejection
- Departure-package mismatch rejection
- Booking confirmation
- Insufficient seat rejection
- Concurrent booking confirmation test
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

Export sanitized Postman requests.

Never commit active tokens or private credentials.

## 24. Development Priority

### Priority 0 — Mandatory

- TourCompany
- TourPackage
- PackageBooking
- PackageDeparture
- Entity relationships
- Company verification
- Package CRUD
- Booking lifecycle
- Price calculation
- Seat availability
- DTO and AutoMapper
- Authentication and authorization
- Filtering and pagination
- Postman testing

PackageDeparture is required for the current
PackageBooking relationship.

### Priority 1 — Supporting Features

- PackageItinerary
- PackageMedia
- Advanced filtering
- Featured packages
- Detailed company profiles

Complete all six assigned models before final integration.

### Priority 2 — Future Features

- Online payments
- Reviews and ratings
- Automated refunds
- Company revenue analytics
- Dynamic pricing

Do not delay mandatory academic requirements
for optional future features.

## 25. GitHub Contribution Workflow

Suggested milestone commits:

1. Add company marketplace models and enums
2. Configure entity relationships
3. Implement company DTOs and mapping
4. Implement company verification services
5. Implement tour package services
6. Implement departure and booking services
7. Implement itinerary and media management
8. Add controllers and Postman tests

Before committing:

```powershell
git status
git diff
git add .
git diff --cached
git commit -m "Describe the completed marketplace feature"
git push origin feature/sohid-company-marketplace
```

Review staged files before committing.

Commit only work you have implemented,
reviewed or meaningfully tested.

Create a pull request from the feature branch to develop.

Coordinate shared file changes with the team lead.

## 26. Final Completion Checklist

- [ ] GitHub access confirmed
- [ ] Assigned feature branch synchronized
- [ ] Project builds and runs
- [ ] Local database configured
- [ ] Six assigned models implemented
- [ ] Entity relationships configured
- [ ] DTO validation implemented
- [ ] AutoMapper mappings tested
- [ ] Repository operations implemented
- [ ] Business services implemented
- [ ] API controllers implemented
- [ ] Company verification tested
- [ ] Package CRUD tested
- [ ] Package publication tested
- [ ] Itinerary and media tested
- [ ] Departure management tested
- [ ] Booking price calculation verified
- [ ] Seat availability and concurrency tested
- [ ] Authentication and ownership tested
- [ ] Filtering and pagination tested
- [ ] Postman collection exported
- [ ] No secrets committed
- [ ] Feature branch pushed
- [ ] Pull request submitted
- [ ] Shared database integration coordinated

## 27. Team Communication

Inform the team lead when:

- Initial setup is successful.
- Models and relationships are complete.
- Local migration is ready for review.
- Company verification API works.
- Package and booking APIs work.
- Testing is complete.
- Integration blockers occur.

Report actual progress and contribution honestly.

---

Explore Bangladesh 360
One Country. Endless Experiences.
