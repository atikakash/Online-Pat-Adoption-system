# Online Pet Adoption System

A full-featured ASP.NET Core MVC web application for pet adoption, enabling users to browse pets, submit adoption requests, and manage pet listings with role-based access control.

## Features

- **User Roles:** Admin, Shelter, Adopter
- **Pet Management:** CRUD operations for pets with image upload
- **Adoption Requests:** Submit, track, approve/reject adoption applications
- **Favorites:** Save favorite pets for later
- **Dashboard:** Role-specific dashboards with statistics
- **Search & Filter:** Browse pets by category, breed, age, and location

## Tech Stack

- ASP.NET Core MVC (.NET 10.0)
- Entity Framework Core
- SQLite / SQL Server
- BCrypt for password hashing

## Getting Started

### Prerequisites

- .NET 10.0 SDK
- SQLite (or SQL Server for production)

### Installation

1. Clone the repository
2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Apply database migrations:
   ```bash
   dotnet ef database update
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

5. Open browser at `http://localhost:5000`

### Default Admin Account

After seeding, an admin account is created:
- **Email:** admin@petadoption.com
- **Password:** Admin123!

## Project Structure

```
OnlinePetAdoption/
├── Controllers/       # MVC Controllers
├── Models/           # Entity models and ViewModels
├── Views/            # Razor views
├── Data/             # Database context
├── Services/         # Business logic
└── wwwroot/          # Static files (CSS, JS, images)
```

## User Roles

| Role | Description |
|------|-------------|
| Admin | Manage users, pets, categories, and adoption requests |
| Shelter | Add/manage pets, respond to adoption requests |
| Adopter | Browse pets, submit adoption requests, save favorites |

## License

MIT
