# AI Interview Preparation Portal

An ASP.NET Core 8 interview-preparation portal where users can register, practice mock interviews, browse coding and HR questions, upload resumes, receive AI-style feedback, and track progress on a dashboard.

## Highlights

- Mock interviews for coding, HR, or mixed practice
- Coding and HR question bank with difficulty filters
- Deterministic AI-style feedback for interview answers
- Resume upload with ATS-style scoring guidance
- Progress dashboard with Chart.js score trends
- ASP.NET Identity authentication
- EF Core data access with SQLite for local development
- SQL Server-ready configuration for production deployment
- Bootstrap 5 Razor UI

## Tech Stack

| Area | Technology |
| --- | --- |
| Backend | ASP.NET Core 8 MVC |
| Language | C# |
| Authentication | ASP.NET Identity |
| ORM | Entity Framework Core |
| Local Database | SQLite |
| Production Database | SQL Server or Azure SQL |
| Frontend | Razor Views, Bootstrap 5 |
| Charts | Chart.js |
| CI | GitHub Actions |
| Deployment | Azure App Service or IIS |

## Project Structure

```text
Controllers/       MVC controllers for account, dashboard, interviews, questions, resumes
Data/              EF Core DbContext and seed data
Models/            Identity user and domain entities
Services/          AI-style feedback and resume scoring service
ViewModels/        Request and page models
Views/             Razor views
wwwroot/           CSS, JavaScript, uploads folder placeholder
App_Data/          Local data-protection key folder placeholder
.github/workflows/ GitHub Actions build workflow
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Git

### Run Locally

Clone the repository and run:

```powershell
dotnet restore
dotnet run
```

Open:

```text
http://localhost:5098
```

The app creates a local SQLite database file named `app.db` on first run and seeds starter questions automatically.

## Login Flow

1. Open `http://localhost:5098`.
2. Click **Get started**.
3. Register with any email and a password like `Password123!`.
4. Use the dashboard, question bank, mock interviews, and resume upload pages.

## Database Configuration

Local development uses SQLite by default:

```json
{
  "DatabaseProvider": "Sqlite",
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db"
  }
}
```

For SQL Server, set `DatabaseProvider` to `SqlServer` and update `DefaultConnection`:

```json
{
  "DatabaseProvider": "SqlServer",
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=AIInterviewPreparationPortal;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

For Azure App Service, store these as app settings:

```text
DatabaseProvider=SqlServer
ConnectionStrings__DefaultConnection=<your Azure SQL connection string>
```

## GitHub Upload Steps

From the project folder:

```powershell
git init
git add .
git commit -m "Initial commit"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/ai-interview-preparation-portal.git
git push -u origin main
```

After pushing, GitHub Actions will run the `.NET Build` workflow.

## Deployment

### Azure App Service

1. Create an Azure App Service for .NET 8.
2. Create an Azure SQL Database.
3. Configure `DatabaseProvider=SqlServer`.
4. Configure `ConnectionStrings__DefaultConnection`.
5. Publish from Visual Studio, GitHub Actions, or `dotnet publish`.

### IIS

1. Install the .NET 8 Hosting Bundle.
2. Publish the project:

```powershell
dotnet publish -c Release
```

3. Point the IIS site to the publish folder.
4. Configure a SQL Server connection string.

## Notes

- Uploaded resumes are stored under `wwwroot/uploads`, which is ignored by Git except for `.gitkeep`.
- Local SQLite files are ignored by Git.
- Local data-protection keys are ignored by Git.
- `AiFeedbackService` is deterministic and does not require an API key. It can be replaced later with Azure OpenAI or OpenAI API scoring.

## Future Enhancements

- Admin screens for adding and editing question bank items
- Timed coding challenges with test-case execution
- JWT API for a separated React frontend
- Real AI feedback integration with Azure OpenAI or OpenAI
- Exportable interview feedback reports
