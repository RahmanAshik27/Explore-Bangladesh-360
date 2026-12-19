# Explore Bangladesh 360 — Team Setup Guide

## 1. Required Software

- Visual Studio 2026 Community
- ASP.NET and Web Development workload
- .NET 10 SDK
- Git
- SQL Server and SSMS
- Postman

## 2. Repository Access

Accept the GitHub collaborator invitation before cloning.

Open Visual Studio Developer PowerShell.

```powershell
git clone https://github.com/RahmanAshik27/Explore-Bangladesh-360.git

cd Explore-Bangladesh-360
```

## 3. Assigned Feature Branches

| Member | Branch |
|---|---|
| Ashik | feature/ashik-destination |
| Mostafiz | feature/mostafiz-tour-planner |
| Sohid | feature/sohid-company-marketplace |
| Adib | feature/adib-guide-marketplace |

Example for Adib:

```powershell
git switch feature/adib-guide-marketplace
git pull origin feature/adib-guide-marketplace
git merge origin/develop
```

Always work on your assigned branch.

## 4. Open the Backend Solution

Open backend/backend.slnx in Visual Studio.

The solution contains three projects:

- ExploreBangladesh360.API
- ExploreBangladesh360.BLL
- ExploreBangladesh360.DAL

Set ExploreBangladesh360.API as the startup project.

## 5. Restore Dependencies

Open Developer PowerShell from the backend folder.

```powershell
dotnet restore backend.slnx
dotnet tool restore
dotnet build backend.slnx
```

## 6. Configure the Database and JWT

Follow DATABASE_GUIDE.md before running the API.

Do not store credentials in appsettings.json or GitHub.

## 7. Run the API

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"

dotnet run --project ExploreBangladesh360.API
```

Check the listening URL in the terminal.

## 8. Test Using Postman

Import the collection from the postman folder
when the collection becomes available.

Set baseUrl to the actual running API URL.

Register a test tourist account with a unique email.
Log in and test the protected profile endpoint.

## 9. Development Rules

- Create models and repositories in DAL.
- Create DTOs, mapping profiles and services in BLL.
- Create controllers in API.
- Do not access DbContext directly from controllers.
- Reuse the common repository and pagination helper.
- Apply authorization to protected endpoints.
- Coordinate shared model changes with the team lead.
- Do not modify another member's module without discussion.

## 10. Git Workflow

Before starting new work:

```powershell
git fetch origin
git merge origin/develop
```

After completing and testing a feature:

```powershell
git status
git add .
git diff --cached
git commit -m "Describe the completed feature"
git push
```

Review staged files before committing.
Never commit credentials or active tokens.

Create a pull request from your feature branch
to develop after testing.

## 11. Setup Completion Checklist

- [ ] GitHub access confirmed
- [ ] Repository cloned
- [ ] Assigned branch selected
- [ ] Dependencies restored
- [ ] User Secrets configured
- [ ] Database connection successful
- [ ] Solution builds successfully
- [ ] API runs successfully
- [ ] Postman authentication test successful
