# Explore Bangladesh 360
## Individual Development Guide — Ashik

**Assigned Module:** Destination Discovery  
**Additional Responsibility:** Team Lead and System Integration  
**Target Contribution:** 25%  
**Group:** 08 | Section B

---

## 1. Module Objective

Develop the central destination discovery system
of Explore Bangladesh 360.

The module will allow tourists to:

- Explore divisions and districts of Bangladesh.
- Discover popular tourist destinations.
- Browse destinations by category.
- Search and filter tourist attractions.
- Discover featured destinations and hidden gems.
- View destination history and travel information.
- Explore destination images, videos and 360-degree media.
- Access estimated entry fees and travel recommendations.
- View safety and accessibility information.

Administrators will manage destination information,
geographic records, categories and media.

## 2. Team Lead Responsibilities

- Design and maintain the common project foundation.
- Coordinate the three-tier architecture.
- Maintain authentication and authorization.
- Manage shared database migrations.
- Maintain common repository and pagination components.
- Coordinate GitHub branches and pull requests.
- Review cross-module relationships.
- Coordinate backend and frontend integration.
- Maintain project documentation.
- Coordinate final testing and academic submission.

The 25% contribution is a planning target.
Actual contributions must be reviewed honestly.

## 3. GitHub Repository

Repository:

https://github.com/RahmanAshik27/Explore-Bangladesh-360

Assigned feature branch:

feature/ashik-destination

Shared integration branch:

develop

Stable release branch:

main

The common foundation is prepared on develop.

After the foundation push, synchronize the assigned
feature branch before starting module-specific development.

```powershell
git fetch origin
git switch feature/ashik-destination
git merge origin/develop
```

## 4. Project Setup

Follow:

- [Team Setup Guide](../TEAM_SETUP.md)
- [Database Guide](../DATABASE_GUIDE.md)

Open backend/backend.slnx in Visual Studio.

From the backend folder:

```powershell
dotnet restore backend.slnx
dotnet tool restore
dotnet build backend.slnx
```

Configure database and JWT settings using User Secrets.

## 5. Existing Foundation Status

The following components have been prepared:

- Three-tier architecture
- ApplicationDbContext
- ApplicationUser
- Identity and JWT authentication
- Four application roles
- Authentication DTOs and services
- Authentication controller
- Generic repository and DI registration
- Common pagination
- AutoMapper registration
- Initial database migration
- Five destination-related domain models
- Entity configuration classes

The latest solution build was successful.

Destination CRUD APIs, actual destination DTO mappings,
sample geographic data and complete module testing
remain under development.

## 6. Assigned Database Models

Location:

ExploreBangladesh360.DAL/Model/

The following five domain models already exist.

### 6.1 Division.cs

| Field | Type |
|---|---|
| Id | int |
| Name | string |
| NameBn | string? |
| Description | string? |

Relationships:

- Division to District: One-to-Many

Division names must be unique.

### 6.2 District.cs

| Field | Type |
|---|---|
| Id | int |
| DivisionId | int |
| Name | string |
| NameBn | string? |
| Description | string? |
| CoverImageUrl | string? |

Relationships:

- Division to District: One-to-Many
- District to Destination: One-to-Many

Unique combination:

DivisionId + Name

### 6.3 DestinationCategory.cs

| Field | Type |
|---|---|
| Id | int |
| Name | string |
| NameBn | string? |
| Description | string? |
| ImageUrl | string? |
| IsActive | bool |

Relationship:

- DestinationCategory to Destination: One-to-Many

Category names must be unique.

Proposed categories:

- Beaches
- Hills and Mountains
- Forests and Wildlife
- Historical Places
- Archaeological Sites
- Religious Places
- Rivers and Wetlands
- Cultural Attractions
- Adventure Destinations
- Urban Attractions

### 6.4 Destination.cs

| Field | Type |
|---|---|
| Id | int |
| DistrictId | int |
| CategoryId | int |
| Name | string |
| NameBn | string? |
| ShortDescription | string |
| Description | string |
| History | string? |
| Address | string? |
| Latitude | decimal? |
| Longitude | decimal? |
| BestVisitingSeason | string? |
| OpeningHours | string? |
| EstimatedEntryFee | decimal? |
| RecommendedVisitMinutes | int? |
| TravelTips | string? |
| SafetyNotes | string? |
| AccessibilityNotes | string? |
| IsFeatured | bool |
| IsHiddenGem | bool |
| IsPublished | bool |
| SourceUrl | string? |
| LastVerifiedAt | DateTime? |
| CreatedAt | DateTime |
| UpdatedAt | DateTime? |

Relationships:

- District to Destination: One-to-Many
- DestinationCategory to Destination: One-to-Many
- Destination to DestinationMedia: One-to-Many

New destinations begin as unpublished records.

### 6.5 DestinationMedia.cs

| Field | Type |
|---|---|
| Id | int |
| DestinationId | int |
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

- Destination to DestinationMedia: One-to-Many

Only one cover image is allowed per destination.

## 7. Existing Enum

Reuse DAL/Enums/MediaType.cs:

- Image = 1
- Video = 2
- Panorama360 = 3

Do not create duplicate enums.

## 8. Database Configuration

Existing files inside DAL/Configurations:

- DivisionConfiguration.cs
- DistrictConfiguration.cs
- DestinationCategoryConfiguration.cs
- DestinationConfiguration.cs
- DestinationMediaConfiguration.cs

Existing configurations include:

- Primary and foreign keys
- Unique geographic and category indexes
- Destination search indexes
- Decimal precision
- Latitude and longitude constraints
- Non-negative entry fee constraint
- Positive recommended visit duration
- Unique cover image constraint
- Media type and sort order constraints
- Restrict delete behavior

Preserve these configurations.

Existing DbSets:

- Divisions
- Districts
- DestinationCategories
- Destinations
- DestinationMedia

## 9. DTO Development

Create DTOs inside BLL/DTOs/DestinationDiscovery/.

### Division DTOs

- DivisionDTO.cs
- CreateDivisionDTO.cs
- UpdateDivisionDTO.cs

### District DTOs

- DistrictDTO.cs
- CreateDistrictDTO.cs
- UpdateDistrictDTO.cs

### Category DTOs

- DestinationCategoryDTO.cs
- CreateDestinationCategoryDTO.cs
- UpdateDestinationCategoryDTO.cs

### Destination DTOs

- DestinationDTO.cs
- DestinationDetailsDTO.cs
- CreateDestinationDTO.cs
- UpdateDestinationDTO.cs
- DestinationFilterDTO.cs

### Media DTOs

- DestinationMediaDTO.cs
- CreateDestinationMediaDTO.cs
- UpdateDestinationMediaDTO.cs

Use Data Annotations for validation.

DestinationFilterDTO should inherit PaginationRequest.

Public listing DTOs should contain only information
required for destination cards.

Detailed DTOs should include extended travel information
and relevant media records.

## 10. AutoMapper

Create:

BLL/Mapper/DestinationMappingProfile.cs

Inherit AutoMapper.Profile.

Configure mappings between destination entities and DTOs.

The common AutoMapper registration scans the BLL assembly.

Do not allow input mappings to overwrite:

- Primary keys
- CreatedAt
- UpdatedAt
- Administrative publication fields

Assign server-controlled fields inside the service layer.

Test mapping configuration before final integration.

## 11. Repository Layer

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

Use specialized repositories if complex queries
or atomic media operations require them.

Register additional repositories in:

DAL/DependencyInjection.cs

## 12. Business Logic Layer

Create interfaces inside BLL/Interfaces:

- IDivisionService.cs
- IDistrictService.cs
- IDestinationCategoryService.cs
- IDestinationService.cs
- IDestinationMediaService.cs

Create implementations inside BLL/Services:

- DivisionService.cs
- DistrictService.cs
- DestinationCategoryService.cs
- DestinationService.cs
- DestinationMediaService.cs

Register services using AddScoped in:

BLL/DependencyInjection.cs

Preserve existing authentication and AutoMapper registration.

## 13. API Controllers

Create API Controller - Empty files inside API/Controllers:

- DivisionsController.cs
- DistrictsController.cs
- DestinationCategoriesController.cs
- DestinationsController.cs
- DestinationMediaController.cs

Controllers must call BLL services.

Do not access ApplicationDbContext directly from controllers.

## 14. Proposed API Endpoints

### Division Management

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/divisions | Public |
| GET | /api/divisions/{id} | Public |
| POST | /api/divisions | Admin |
| PUT | /api/divisions/{id} | Admin |
| DELETE | /api/divisions/{id} | Admin |

### District Management

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/districts | Public |
| GET | /api/districts/{id} | Public |
| GET | /api/divisions/{id}/districts | Public |
| POST | /api/districts | Admin |
| PUT | /api/districts/{id} | Admin |
| DELETE | /api/districts/{id} | Admin |

### Destination Category Management

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/destinationcategories | Public |
| GET | /api/destinationcategories/{id} | Public |
| POST | /api/destinationcategories | Admin |
| PUT | /api/destinationcategories/{id} | Admin |
| DELETE | /api/destinationcategories/{id} | Admin |

### Destination Management

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/destinations | Public |
| GET | /api/destinations/{id} | Public |
| GET | /api/destinations/featured | Public |
| GET | /api/destinations/hidden-gems | Public |
| GET | /api/destinations/admin | Admin |
| POST | /api/destinations | Admin |
| PUT | /api/destinations/{id} | Admin |
| DELETE | /api/destinations/{id} | Admin |
| PUT | /api/destinations/{id}/publish | Admin |
| PUT | /api/destinations/{id}/unpublish | Admin |

### Destination Media

| Method | Endpoint | Access |
|---|---|---|
| GET | /api/destinations/{id}/media | Public |
| POST | /api/destinations/{id}/media | Admin |
| PUT | /api/destinationmedia/{id} | Admin |
| PUT | /api/destinationmedia/{id}/cover | Admin |
| DELETE | /api/destinationmedia/{id} | Admin |

These endpoints are proposed implementation contracts.

Public endpoints must not expose unpublished destinations.

## 15. Filtering and Pagination

Example:

GET /api/destinations?page=1&pageSize=10

Proposed filters:

- search
- divisionId
- districtId
- categoryId
- isFeatured
- isHiddenGem
- minEntryFee
- maxEntryFee

Reuse:

- PaginationRequest
- PagedResult
- PaginationHelper

Apply a consistent OrderBy before pagination.

Use database-level filtering and pagination.

Do not load the entire destination dataset
into memory before filtering.

## 16. Destination Business Rules

- District and category must exist.
- Category must be active before publication.
- Destination name and descriptions are required.
- Latitude must be between -90 and 90.
- Longitude must be between -180 and 180.
- Entry fee cannot be negative.
- Null entry fee means unknown.
- Zero entry fee means free entry.
- Recommended visit duration must be positive.
- Public listings return published destinations only.
- Referenced geographic records must not be deleted.
- Destinations referenced by other modules should
  be unpublished rather than permanently deleted.
- Travel information should include reliable sources.
- Estimated costs must not be presented as guaranteed.

## 17. Media Business Rules

- Each destination can contain multiple media records.
- Only images can be cover media.
- Each destination can have at most one cover image.
- Media URLs must be validated.
- SortOrder cannot be negative.
- Store attribution and license information.
- Use properly licensed or original media.
- Do not claim ordinary photographs are 360-degree media.

Cover image replacement must be atomic.

## 18. Authentication and Authorization

Existing roles:

- Admin
- Tourist
- TourCompany
- Guide

Public users can discover published destinations.

Administrators manage destination information.

Pending common authentication work:

- Secure Admin account provisioning
- Positive Admin authorization test
- Final runtime verification
- Authentication documentation review

Never hardcode an administrator password.

Do not create a public endpoint for assigning Admin roles.

## 19. Sample Dataset

Prepare a small verified dataset for the initial demo.

### Geographic Data

Target:

- 8 divisions
- 64 districts

### Example Destinations

- Cox's Bazar Sea Beach
- Sajek Valley
- Sundarbans
- Jaflong
- Ratargul Swamp Forest
- Kuakata Sea Beach
- Saint Martin's Island
- Paharpur
- Ahsan Manzil
- Lalbagh Fort

These are proposed dataset entries,
not confirmation of existing database records.

Verify district associations, source information,
access restrictions, fees and media licenses.

Unknown information should remain null
rather than being invented.

Create reusable seed data without duplicate records.

## 20. Postman Testing

Use the project collection:

Explore Bangladesh 360

Create folder:

Destination Discovery

### Example 1 — Create Division

POST /api/divisions

Authorization: Admin Bearer Token

```json
{
  "name": "Dhaka",
  "nameBn": "ঢাকা",
  "description": "A division of Bangladesh"
}
```

### Example 2 — Create District

POST /api/districts

```json
{
  "divisionId": 1,
  "name": "Dhaka",
  "nameBn": "ঢাকা"
}
```

### Example 3 — Create Destination Category

POST /api/destinationcategories

```json
{
  "name": "Historical Places",
  "nameBn": "ঐতিহাসিক স্থান"
}
```

### Example 4 — Create Destination

POST /api/destinations

```json
{
  "districtId": 1,
  "categoryId": 1,
  "name": "Ahsan Manzil",
  "shortDescription": "A historic palace in Dhaka.",
  "description": "A historical attraction in Old Dhaka.",
  "address": "Kumartoli, Old Dhaka"
}
```

Replace example IDs with actual database IDs.

These JSON examples are proposed request contracts.

### Required Test Cases

- Create division
- Duplicate division rejection
- Create district
- Create category
- Create destination
- Retrieve destination details
- Update destination
- Publish and unpublish destination
- Public access restrictions
- Search and filtering
- Pagination
- Invalid foreign key rejection
- Invalid coordinate rejection
- Negative entry fee rejection
- Media creation
- Cover image replacement
- Unauthorized modification rejection
- Referenced record deletion protection

Export sanitized Postman requests.

## 21. Shared Database Management

The team lead is responsible for integrated migrations.

Before applying any shared migration:

1. Review the model changes.
2. Review foreign keys and constraints.
3. Check migration history.
4. Test the migration against a local database.
5. Review generated SQL.
6. Arrange a backup or recovery plan.
7. Apply the approved migration.
8. Verify database tables and application behavior.

Do not apply experimental member migrations
directly to the shared database.

Coordinate migration snapshots during integration.

## 22. Cross-Module Integration

### Mostafiz

Provides:

- TourPlan
- ItineraryActivity
- TransportRoute
- BudgetItem

Reuses Destination and District.

### Sohid

Provides:

- TourCompany
- TourPackage
- PackageBooking
- PackageItinerary
- PackageMedia
- PackageDeparture

Reuses Destination, District and common enums.

### Adib

Provides:

- GuideProfile
- GuideApplication
- GuideBooking
- GuideServiceArea
- GuideLanguage
- GuideAvailability

Reuses ApplicationUser, Destination and District.

GuideBooking will optionally reference TourPlan
after coordinated integration.

Do not create duplicate shared entities.

## 23. GitHub Integration Workflow

Maintain the following branches:

- main
- develop
- feature/ashik-destination
- feature/mostafiz-tour-planner
- feature/sohid-company-marketplace
- feature/adib-guide-marketplace

Foundation push:

- Review common code.
- Review documentation.
- Export sanitized Postman collection.
- Verify build and runtime.
- Check package versions and vulnerabilities.
- Remove temporary files and secrets.
- Push the foundation to develop.
- Synchronize member feature branches.
- Confirm collaborator access.

Module integration:

- Review member pull requests.
- Resolve shared file conflicts.
- Coordinate database migrations.
- Run integration tests.
- Merge verified changes into develop.
- Release stable milestones to main.

Do not fabricate contribution records.

## 24. Frontend Integration

Planned frontend technology:

React

Initial frontend priorities:

- Main homepage
- Navigation
- Login and registration
- Destination listing
- Destination details
- Tour planner
- Tour company marketplace
- Tour guide marketplace
- Role-based dashboards

Connect frontend features to working backend APIs.

Use proper CORS configuration and authentication.

Do not expose database credentials or JWT signing keys
in frontend source code.

Clearly distinguish working API-connected features
from prototype screens.

## 25. Development Priority

### Priority 0 — First Foundation Push

- Common architecture
- Database foundation
- Authentication
- Generic repository
- Pagination
- AutoMapper registration
- Team setup documentation
- Individual member guides
- Sanitized Postman collection
- Build and security verification
- GitHub foundation push

### Priority 1 — Destination Module

- Secure Admin provisioning
- Geographic management
- Category management
- Destination CRUD
- DTO mapping
- Search and filtering
- Pagination
- Media management
- Sample dataset
- Postman testing

### Priority 2 — Team Integration

- Member module review
- Shared migration integration
- Cross-module testing
- Frontend development
- Final documentation
- Demo and viva preparation

### Future Scope

Preserve the complete 14-module project vision.

Do not claim unfinished future modules
as implemented functionality.

## 26. Suggested Milestone Commits

1. Initialize shared backend foundation
2. Add geographic and category APIs
3. Implement destination DTOs and mapping
4. Implement destination CRUD and publication
5. Add destination filtering and pagination
6. Implement destination media management
7. Add verified tourism seed data
8. Add destination Postman tests
9. Integrate team modules
10. Connect frontend to backend APIs

Commit only genuine completed or reviewed work.

## 27. Final Completion Checklist

- [ ] Common foundation pushed
- [ ] Member branches synchronized
- [ ] Collaborator access confirmed
- [ ] Cross-PC setup verified
- [ ] Secure Admin account configured
- [ ] Geographic APIs implemented
- [ ] Category APIs implemented
- [ ] Destination CRUD implemented
- [ ] Destination DTO mapping tested
- [ ] Filtering and pagination tested
- [ ] Media management tested
- [ ] Sample dataset prepared
- [ ] Authorization tested
- [ ] Postman collection exported
- [ ] Member modules integrated
- [ ] Shared migrations verified
- [ ] Frontend connected to backend
- [ ] Final documentation completed
- [ ] Actual team contributions reviewed
- [ ] Demo and viva preparation completed

---

Explore Bangladesh 360
One Country. Endless Experiences.
