# FinanceApp
# Personal Finance Management System

FinanceApp is a lightweight and fully functional ASP.NET Core MVC web application for managing personal finances.  
It provides functionality to record, categorize, filter, and analyze income and expenses, including chart-based visualization and category management.

---

## Overview

**Purpose:**  
This project demonstrates a full-stack ASP.NET Core MVC application for educational and examination contexts (e.g., software engineering or final apprenticeship projects).  
It focuses on clean architecture, database integration via Entity Framework Core, and intuitive financial data visualization.

**Key Features:**
- CRUD operations for <b>entries</b> and <b>categories</b>
- <b>Income</b> and <b>expense</b> classification
- <b>Filtering</b> by description, date range, type, and category
- Statistical overview (totals, averages, filtered data)
- Top 5 entries chart (Chart.js)
- Responsive Bootstrap-based UI

---

## Technology Stack

| Layer / Purpose         | Technology / Framework |
|--------------------------|------------------------|
| Web Framework            | ASP.NET Core MVC (v9.0) |
| Database ORM             | Entity Framework Core (SQLite) |
| Frontend Styling         | Bootstrap 5.3 |
| Charts / Visualization   | Chart.js 4.4 |
| Language                 | C# 12 |
| Views                    | Razor (.cshtml) |
| Validation               | Data Annotations |
| Data Access              | LINQ / EF Core |
| Configuration            | appsettings.json & SQLite |

---

## Project Structure

```
FinanceApp/
│
├── Controllers/
│   ├── HomeController.cs          # Dashboard, filtering, statistics
│   ├── EntriesController.cs       # CRUD operations for financial entries
│   └── CategoriesController.cs    # CRUD operations for categories (with reassignment logic)
│
├── Data/
│   └── AppDbContext.cs            # EF Core database context and model configuration
│
├── Models/
│   ├── Entry.cs                   # Financial transaction model
│   └── Category.cs                # Category model with color and relationship
│
├── ViewModels/
│   ├── EntryFilterViewModel.cs    # View model for filtering and display
│   └── StatsViewModel.cs          # View model for statistics and chart data
│
├── Views/
│   ├── Categories/                # CRUD Razor pages for categories
│   ├── Entries/                   # CRUD Razor pages for entries
│   ├── Home/                      # Overview (Index) and Statistics views
│   ├── Shared/                    # Layout (_Layout.cshtml), Error view
│   └── _ViewImports.cshtml, _ViewStart.cshtml
│
├── wwwroot/
│   ├── css/site.css               # Custom styling
│   └── js/                        # Client-side scripts (Chart.js via CDN)
│
├── Program.cs                     # Application entry point and middleware setup
├── GlobalUsings.cs                # Centralized using directives
├── appsettings.json               # Configuration (SQLite connection)
└── README.md
```

---

## Database

The application uses **Entity Framework Core (Code-First)** with **SQLite** as the database.

### Default connection string
```csharp
"ConnectionStrings": {
  "DefaultConnection": "Data Source=app.db"
}
```

### Automatic migrations
The database schema is automatically created or updated on startup:
```csharp
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}
```

---

## Installation and Setup

### Prerequisites
- .NET SDK 9.0 (or compatible version)
- Visual Studio 2022 / Rider / VS Code
- SQLite installed or available through EF Core
- Internet connection (for CDN libraries)

### Steps

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/FinanceApp.git
   cd FinanceApp
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Run database migrations (optional, handled automatically):
   ```bash
   dotnet ef database update
   ```

4. Start the application:
   ```bash
   dotnet run
   ```

5. Open your browser and navigate to:
   ```
   https://localhost:5001
   ```

---

## Usage

### Categories
- Create, edit, and delete categories
- Each category has a name and a color (Hex code)
- Entries can be reassigned to other categories during deletion

### Entries
- Record income or expense transactions
- Assign each entry to a category
- Filter by description, date, type, or category
- Edit or delete existing entries

### Statistics
- Displays total and filtered summaries (counts, sums, averages)
- Top 5 entries visualized via Chart.js bar chart

---

## Architecture

FinanceApp follows a **Model–View–Controller (MVC)** pattern:

- **Models** – Define business entities and data validation
- **Views** – Razor templates for rendering UI
- **Controllers** – Handle routing, logic, and interaction between model and view
- **ViewModels** – Provide data binding for views with multiple entities or filters

Data is persisted via **Entity Framework Core (DbContext)**, and all CRUD operations are asynchronous (`async/await`).

---

## Example Screens (optional placeholders)

You can include screenshots of your running application here:

```
/docs/screenshots/dashboard.png
/docs/screenshots/statistics.png
/docs/screenshots/category-management.png
```

---

## Author
**Daniel Fitz, MBA, MSc, BSc**  
Vienna, Austria  
Developer & Security Technologist — *Post-Quantum Cryptography, Blockchain/Digital Ledger & Simulation*  
C/C++ · C# · Java · Python · Visual Basic · ABAP · JavaScript/TypeScript

International Accounting · Macroeconomics & International Relations · Physiotherapy · Computer Sciences  
Former Officer of the German Federal Armed Forces

---

## License
**MIT License** — free for educational and research use.  
Attribution required for redistribution or commercial adaptation.

---

> "Balance is not the absence of debt.  
> It’s the awareness of every transaction’s echo in time."  
> — Daniel Fitz, 2025