# Portfolio Website & Admin Panel

A personal portfolio built with ASP.NET Core MVC. The content is stored in SQL Server and managed from an admin panel.

![Homepage](docs/screenshots/home.png)

## Features

**Website**
- Project filtering by category
- CV download
- Contact form that saves messages to the database

**Admin panel**
- Content management with form validation
- Project image and PDF CV upload
- Inbox with search, sorting and read/unread status
- Dashboard with project and message statistics

## Technologies

C# · .NET 10 · ASP.NET Core MVC · Entity Framework Core 10 · SQL Server · Bootstrap 5 · JavaScript · SweetAlert2

## Screenshots
The content shown is sample data.

### Projects
![Projects](docs/screenshots/projects.png)

### Dashboard
![Dashboard](docs/screenshots/admin-dashboard.png)

### Inbox
![Inbox](docs/screenshots/admin-inbox.png)

### Project Form
![Project form](docs/screenshots/admin-project-form.png)

## Project Structure

| Folder | Content |
| --- | --- |
| `Areas/Admin/` | Admin panel |
| `ViewComponents/` | Sections of the website |
| `Entities/` | Database models and validation rules |
| `Context/` | EF Core database context |
| `Migrations/` | Database changes |

## Run Locally

You need the .NET 10 SDK and SQL Server. If needed, change the connection string in `MyAcademy_PortfolioProject/Context/PortfolioContext.cs`.

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project MyAcademy_PortfolioProject
dotnet run --project MyAcademy_PortfolioProject --launch-profile https
```

- Website: `https://localhost:7156`
- Admin panel: `https://localhost:7156/Admin`

The database starts empty, so add your content from the admin panel first.