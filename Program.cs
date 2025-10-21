// ==========================================================
//  PROJECT: FinanceApp
//  FILE: Program.cs
//  DESCRIPTION:
//  Entry point of the FinanceApp ASP.NET Core MVC application.
//  Configures services, database context (SQLite), middleware,
//  and routing. Automatically applies database migrations on
//  startup to ensure schema consistency.
// ==========================================================

using Microsoft.EntityFrameworkCore;
using FinanceApp.Data;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------
//  SERVICE CONFIGURATION
// ----------------------------------------------------------

// Add MVC controllers and views
builder.Services.AddControllersWithViews();

// Configure SQLite database connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// ----------------------------------------------------------
//  APPLICATION BUILD
// ----------------------------------------------------------
var app = builder.Build();

// Apply pending migrations automatically on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

// ----------------------------------------------------------
//  MIDDLEWARE CONFIGURATION
// ----------------------------------------------------------

// Use custom error handler and HSTS in production
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Enable HTTPS, static files, and routing
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// ----------------------------------------------------------
//  ROUTING
// ----------------------------------------------------------

// Define default route: HomeController → Index action
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ----------------------------------------------------------
//  RUN APPLICATION
// ----------------------------------------------------------
app.Run();
