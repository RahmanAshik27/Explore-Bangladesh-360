# Explore Bangladesh 360

### One Country. Endless Experiences.

A smart tourism and travel management platform designed to help
local and international tourists explore Bangladesh, plan tours,
manage travel budgets, discover tour packages and connect with
tour guides.

## Academic Information

- University: American International University-Bangladesh (AIUB)
- Course: Advanced .NET
- Section: B
- Group: 08

## Technology Stack

- ASP.NET Core Web API (.NET 10)
- C#
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- JWT Authentication
- AutoMapper
- Postman
- React (Planned Frontend)
- Git and GitHub

## Project Architecture

The backend follows a 3-Tier Architecture.

- API: Controllers, authentication and HTTP endpoints
- BLL: Business logic, services, DTOs and mapping
- DAL: Models, repositories, database context and migrations

## Repository Structure

```text
Explore-Bangladesh-360/
├── backend/
│   ├── ExploreBangladesh360.API/
│   ├── ExploreBangladesh360.BLL/
│   ├── ExploreBangladesh360.DAL/
│   └── backend.slnx
├── frontend/
├── docs/
├── postman/
├── tests/
├── dataset/
├── deployment/
└── README.md
```

## Team Responsibilities

| Member | Assigned Module | Target Contribution |
|---|---|---|
| Ashik (Team Lead) | Destination Discovery | 25% |
| Mostafiz | Smart Tour Planner | 25% |
| Sohid | Tour Company Marketplace | 25% |
| Adib | Tour Guide Marketplace | 25% |

Contribution percentages are planning targets.
Actual contributions will be reviewed during integration.

## Git Branches

- main
- develop
- feature/ashik-destination
- feature/mostafiz-tour-planner
- feature/sohid-company-marketplace
- feature/adib-guide-marketplace

## Project Modules

1. Destination Discovery
2. Smart Tour Planner
3. Transportation
4. Budget Management
5. Tour Company Marketplace
6. Tour Guide Marketplace
7. Employment and Recruitment
8. Hospitality Services
9. Culture and Local Experiences
10. Safety and Accessibility
11. Community and Engagement
12. International Tourist Support
13. Business Management
14. Administration

## Development Status

### Foundation Prepared

- Three-tier backend structure
- Entity Framework Core and SQL Server configuration
- Initial database migration
- Common domain models and enums
- Identity and JWT authentication
- Role-based authorization
- Authentication DTOs and services
- Generic repository
- Common pagination helper
- AutoMapper registration

### Under Development

- Destination Discovery
- Smart Tour Planner
- Tour Company Marketplace
- Tour Guide Marketplace

### Planned

- Remaining tourism modules
- React frontend
- Complete API integration
- Deployment

## Getting Started

Team members must follow the setup documentation before
running the project or modifying the database.

## Security Rules

- Never commit database passwords.
- Never commit JWT signing keys.
- Never commit active authentication tokens.
- Use User Secrets for local configuration.
- Use a local database for experimental migrations.
- Coordinate shared database migrations with the team lead.

## Development Workflow

1. Clone the repository.
2. Switch to the assigned feature branch.
3. Synchronize with the develop branch.
4. Restore dependencies and configure User Secrets.
5. Implement and test the assigned module.
6. Commit and push completed work.
7. Submit a pull request for integration.

## Project Status

Academic project under active development.


## Project Documentation

### Common Setup Guides

- [Team Setup Guide](docs/TEAM_SETUP.md)
- [Database and Secrets Guide](docs/DATABASE_GUIDE.md)

### Individual Development Guides

| Member | Assigned Module | Development Guide |
|---|---|---|
| Ashik | Destination Discovery | [Ashik Guide](docs/member-guides/01_ASHIK_GUIDE.md) |
| Mostafiz | Smart Tour Planner | [Mostafiz Guide](docs/member-guides/02_MOSTAFIZ_GUIDE.md) |
| Sohid | Tour Company Marketplace | [Sohid Guide](docs/member-guides/03_SOHID_GUIDE.md) |
| Adib | Tour Guide Marketplace | [Adib Guide](docs/member-guides/04_ADIB_GUIDE.md) |

### API Testing

- [Postman Collection](postman/ExploreBangladesh360.postman_collection.json)

## Contribution Guidelines

- Work on your assigned feature branch.
- Synchronize with develop before starting work.
- Follow the existing three-tier architecture.
- Reuse common models, repositories and services.
- Test every API before submitting a pull request.
- Coordinate database migrations with the team lead.
- Never commit passwords, secret keys or active tokens.
- Report actual development contributions honestly.

## Current Milestone

Shared Backend Foundation — Version 0.1

The foundation is intended to support parallel module
development by all four team members.

Module-specific APIs and frontend development are ongoing.
