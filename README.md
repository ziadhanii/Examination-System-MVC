# Examination System (MVC)

An Examination System web application built with **ASP.NET Core MVC** (`.NET 10`), featuring user/role management, courses, tracks, topics, question pools, and exam management.

## Technologies Used

- **ASP.NET Core MVC** (`net10.0`)
- **Entity Framework Core** (`10.0.2`) with **SQL Server**
- **ASP.NET Core Identity** (`Microsoft.AspNetCore.Identity.EntityFrameworkCore`) for authentication and role-based authorization
- **AutoMapper** (`12.0.1`) for object-to-object mapping
- **Razor Views** & **wwwroot** static assets

## Project Structure

- `Controllers/` — MVC controllers (`AccountController`, `CoursesController`, `HomeController`, `TopicsController`, `TracksController`, `UsersController`)
- `Models/` — Domain entities (`User`, `Student`, `Instructor`, `Track`, `Course`, `Topic`, `Exam`, `QuestionPool`, `Choice`, `StudentAnswer`, etc.)
- `ViewModels/` — View models for MVC views
- `Services/` & `Interfaces/` — Application service layer (`CourseService`, `TrackService`, `TopicService`, `UserService`)
- `Data/` & `Migrations/` — Database seeding and EF Core migrations
- `Mapping/` — AutoMapper profiles
- `Views/` — Razor views

## Getting Started

1. **Configure the database connection**
   Update the `DefaultConnection` string in `appsettings.json` (or `appsettings.Development.json`) to point to your SQL Server instance.

2. **Apply database migrations**
   ```bash
   dotnet ef database update
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```
