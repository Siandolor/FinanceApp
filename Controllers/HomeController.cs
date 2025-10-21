// ==========================================================
//  PROJECT: FinanceApp
//  FILE: HomeController.cs
//  DESCRIPTION:
//  Main application controller handling the home dashboard,
//  entry filtering, search, and financial statistics.
//  Provides logic for dynamic filtering, sorting, and summary views.
// ==========================================================

namespace FinanceApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        // ----------------------------------------------------------
        //  CONSTRUCTOR
        //  Injects the database context for accessing entries
        //  and categories throughout the controller.
        // ----------------------------------------------------------
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        
        // ----------------------------------------------------------
        //  GET: Home/Index
        //  Displays the main dashboard with a list of entries.
        //  Supports multiple filters:
        //   - search: text search in descriptions
        //   - fromDate / toDate: date range
        //   - categoryId: filter by category
        //   - typeFilter: income or expense
        //   - show: limits the number of displayed results (10, 50, all)
        //  Populates EntryFilterViewModel and sends it to the view.
        // ----------------------------------------------------------
        public async Task<IActionResult> Index(string? search, DateTime? fromDate, DateTime? toDate,
                                              int? categoryId, string? typeFilter, string? show)
        {
            var query = _context.Entries
                .Include(e => e.Category)
                .AsQueryable();

            // ---- Apply text search filter ----
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(e => e.Description != null && e.Description.Contains(term));
            }

            // ---- Apply date filters ----
            if (fromDate.HasValue)
            {
                query = query.Where(e => e.Date >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                query = query.Where(e => e.Date <= toDate.Value);
            }

            // ---- Apply category filter ----
            if (categoryId.HasValue)
            {
                query = query.Where(e => e.CategoryId == categoryId);
            }

            // ---- Apply type filter (income/expense) ----
            if (!string.IsNullOrEmpty(typeFilter))
            {
                switch (typeFilter.ToLower())
                {
                    case "income":
                        query = query.Where(e => e.IsIncome);
                        break;
                    case "expense":
                        query = query.Where(e => !e.IsIncome);
                        break;
                }
            }

            // ---- Sort by most recent date ----
            query = query.OrderByDescending(e => e.Date);

            // ---- Handle "show" parameter (pagination / limit) ----
            var showNormalized = (show ?? "10").ToLowerInvariant();
            int? take = showNormalized switch
            {
                "10" => 10,
                "50" => 50,
                "all" => null,
                _ => 10
            };

            var entries = take.HasValue 
                ? await query.Take(take.Value).ToListAsync() 
                : await query.ToListAsync();

            // ---- Build category dropdown for filter selection ----
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToListAsync();

            // ---- Create view model for the view ----
            var vm = new EntryFilterViewModel
            {
                Entries = entries,
                Categories = categories,
                Search = search,
                FromDate = fromDate,
                ToDate = toDate,
                CategoryId = categoryId,
                TypeFilter = typeFilter,
                Show = showNormalized
            };
            return View(vm);
        }
        
        // ----------------------------------------------------------
        //  GET: Home/Statistics
        //  Generates and displays statistical data for entries:
        //   - Total and filtered income/expense counts and sums
        //   - Average values
        //   - Top 5 highest-value entries
        //  Supports filters for date range and category.
        // ----------------------------------------------------------
        public async Task<IActionResult> Statistics(DateTime? fromDate, DateTime? toDate, int? categoryId)
        {
            // ---- Initialize statistics view model ----
            var model = new StatsViewModel
            {
                FromDate = fromDate,
                ToDate = toDate,
                CategoryId = categoryId,
                Categories = _context.Categories
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Name
                    }).ToList()
            };

            // ---- Load all entries with categories ----
            var all = _context.Entries
                .Include(e => e.Category)
                .ToList();

            // ---- Global statistics ----
            model.TotalIncomeCount = all.Count(e => e.IsIncome);
            model.TotalIncomeSum = all.Where(e => e.IsIncome).Sum(e => e.Amount);
            model.AverageIncome = model.TotalIncomeCount > 0 ? model.TotalIncomeSum / model.TotalIncomeCount : 0;

            model.TotalExpenseCount = all.Count(e => !e.IsIncome);
            model.TotalExpenseSum = all.Where(e => !e.IsIncome).Sum(e => e.Amount);
            model.AverageExpense = model.TotalExpenseCount > 0 ? model.TotalExpenseSum / model.TotalExpenseCount : 0;

            // ---- Apply filters ----
            var filtered = all.AsQueryable();
            if (fromDate.HasValue)
                filtered = filtered.Where(e => e.Date >= fromDate.Value);
            if (toDate.HasValue)
                filtered = filtered.Where(e => e.Date <= toDate.Value);
            if (categoryId.HasValue)
                filtered = filtered.Where(e => e.CategoryId == categoryId.Value);

            var flist = filtered.ToList();

            // ---- Filtered statistics ----
            model.FilterIncomeCount = flist.Count(e => e.IsIncome);
            model.FilterIncomeSum = flist.Where(e => e.IsIncome).Sum(e => e.Amount);
            model.FilterAverageIncome = model.FilterIncomeCount > 0 ? model.FilterIncomeSum / model.FilterIncomeCount : 0;

            model.FilterExpenseCount = flist.Count(e => !e.IsIncome);
            model.FilterExpenseSum = flist.Where(e => !e.IsIncome).Sum(e => e.Amount);
            model.FilterAverageExpense = model.FilterExpenseCount > 0 ? model.FilterExpenseSum / model.FilterExpenseCount : 0;

            // ---- Top 5 highest-value entries ----
            model.TopEntries = flist
                .OrderByDescending(e => e.Amount)
                .Take(5)
                .ToList();

            return View(model);
        }

        // ----------------------------------------------------------
        //  ERROR HANDLER
        //  Displays a generic error view.
        //  Response caching is disabled for this action.
        // ----------------------------------------------------------
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
