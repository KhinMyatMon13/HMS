# Hotel Management System (HMS)

A web-based application for hotel **reception desk staff** to manage rooms, guests, menus, and hotel services in one place. It also includes a public-facing home page for guests.

## Features

- **Admin dashboard**: overview page with info boxes showing room status at a glance
- **Room administration**: create, view, edit, and delete rooms
- **Room types**: define room categories such as Single, Double, and Suite
- **Guest management**: register and maintain guest records
- **Menu management**: manage food and beverage items
- **Menu types**: organise menu items into categories
- **Service types**: manage additional hotel services offered to guests
- **Public home page**: landing page with rooms, restaurant menu, and contact sections

## Tech Stack

- **Framework:** ASP.NET Core 2.1 MVC (`netcoreapp2.1`)
- **Language:** C#, TypeScript (via `Microsoft.TypeScript.MSBuild` 3.7.4)
- **Database:** SQL Server with Entity Framework Core (Code-First Migrations)
- **Object mapping:** AutoMapper 9.0.0
- **View engine:** Razor Views (`.cshtml`)
- **Front end:** Bootstrap 4.4.1, Font Awesome 4.7.0
- **UI templates:** AdminLTE-style admin dashboard (reception); RedPlanet (Colorlib) HTML template for the home page (static, not connected to the database)

## Project Structure

```
HMS/
├── Controllers/       # Backend, Guest, Home, Menu, MenuType, Room, RoomType, ServiceType
├── Models/            # Entity classes and DatabaseContext
├── ViewModels/        # View-specific models
├── Views/             # Razor views (one folder per controller + Shared layout)
├── Migrations/        # EF Core database migrations
├── wwwroot/           # Static files (CSS, JS, images, themes)
├── Startup.cs         # Service registration and request pipeline
└── appsettings.json   # Configuration and connection string
```

## Getting Started

### Prerequisites

- [.NET Core 2.1 SDK](https://dotnet.microsoft.com/download/dotnet/2.1) (the project targets `netcoreapp2.1`, so a newer SDK alone is not enough)
- SQL Server or SQL Server LocalDB (included with Visual Studio's "ASP.NET and web development" workload)
- Visual Studio 2019 or later

### Installation

1. **Clone the repository**
   ```bash
   git clone <your-repository-url>
   cd <project-folder>
   ```

2. **Configure the database connection** in `appsettings.json`. The connection string name must be `HMSConnection`:
   ```json
   "ConnectionStrings": {
     "HMSConnection": "Server=(localdb)\\MSSQLLocalDB;Database=HMSDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Create the database** by applying the migrations.

   In the Package Manager Console in Visual Studio:
   ```
   Update-Database
   ```
   or from a terminal in the project folder:
   ```bash
   dotnet ef database update
   ```

4. **Run the application**

   In Visual Studio, press **F5** (or **Ctrl+F5** to run without debugging), or from a terminal:
   ```bash
   dotnet run
   ```

5. **Open the app** at the URL shown in the console (for example `https://localhost:5001`).

## Usage

| Page | Route |
| --- | --- |
| Public home page | `/` |
| Admin dashboard | `/Backend` |
| Rooms | `/Room` |
| Room types | `/RoomType` |
| Guests | `/Guest` |
| Menu | `/Menu` |
| Menu types | `/MenuType` |
| Service types | `/ServiceType` |

Suggested workflow for reception staff:

1. Set up **Room Types** first, then add **Rooms**.
2. Register guests under **Guest**.
3. Manage **Menu**, **Menu Type**, and **Service Type** as needed.
4. Use the **Dashboard** for a quick overview.

## Troubleshooting

| Problem | Fix |
| --- | --- |
| Build errors about missing packages | Right-click the solution and choose **Restore NuGet Packages** |
| Project fails to load or build | Install the .NET Core 2.1 SDK |
| "Cannot open database" or login failed | Check the `HMSConnection` string and make sure SQL Server / LocalDB is running |
| Tables are missing | Run `Update-Database` again and confirm the web project is the startup project |
| HTTPS certificate warning | Run `dotnet dev-certs https --trust` once |
| Port already in use | Change the port in `Properties/launchSettings.json` |

## Future Improvements

- Connect dashboard info boxes to live data (available / occupied / reserved rooms)
- Room booking: make the home page's availability and reservation forms functional
- User login and roles for reception staff
- Booking calendar and check-in / check-out
- Invoice printing and reports
- Upgrade from .NET Core 2.1 (end of support) to a current .NET version
