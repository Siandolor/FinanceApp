// ==========================================================
//  PROJECT: FinanceApp
//  FILE: AppDbContext.cs
//  DESCRIPTION:
//  Entity Framework Core database context for the FinanceApp.
//  Defines the main data entities (Entries and Categories),
//  their relationships, and database configuration.
// ==========================================================

namespace FinanceApp.Data
{
    public class AppDbContext : DbContext
    {
        // ----------------------------------------------------------
        //  CONSTRUCTOR
        //  Injects the database options and passes them to
        //  the base DbContext class for initialization.
        // ----------------------------------------------------------
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // ----------------------------------------------------------
        //  DB SETS
        //  Represents the database tables as entity collections.
        //  Entries  -> Financial transactions (income & expenses)
        //  Categories -> Classification of transactions
        // ----------------------------------------------------------
        public DbSet<Entry> Entries => Set<Entry>();
        public DbSet<Category> Categories => Set<Category>();

        // ----------------------------------------------------------
        //  MODEL CONFIGURATION
        //  Defines entity relationships, precision settings,
        //  and delete behaviors for EF Core.
        // ----------------------------------------------------------
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---- Configure Entry.Amount precision (18 digits, 2 decimals) ----
            modelBuilder.Entity<Entry>()
                .Property(e => e.Amount)
                .HasPrecision(18, 2);

            // ---- Configure one-to-many relationship between Category and Entry ----
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Entries)
                .WithOne(e => e.Category)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade deletion of entries
        }
    }
}
