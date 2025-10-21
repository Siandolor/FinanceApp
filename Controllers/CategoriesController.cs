// ==========================================================
//  PROJECT: FinanceApp
//  FILE: CategoriesController.cs
//  DESCRIPTION:
//  Controller for managing financial categories including
//  creation, editing, viewing, and reassignment of related entries.
// ==========================================================

namespace FinanceApp.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;

        // ----------------------------------------------------------
        //  CONSTRUCTOR
        //  Injects the database context for accessing Category data.
        // ----------------------------------------------------------
        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // ----------------------------------------------------------
        //  GET: Categories
        //  Returns a list of all categories to the Index view.
        // ----------------------------------------------------------
        public async Task<IActionResult> Index()
        {
            return View(await _context.Categories.ToListAsync());
        }

        // ----------------------------------------------------------
        //  GET: Categories/Details/5
        //  Displays detailed information about a specific category.
        //  Returns 404 if the ID is null or not found.
        // ----------------------------------------------------------
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .FirstOrDefaultAsync(m => m.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // ----------------------------------------------------------
        //  GET: Categories/Create
        //  Displays the form for creating a new category.
        // ----------------------------------------------------------
        public IActionResult Create()
        {
            return View();
        }

        // ----------------------------------------------------------
        //  POST: Categories/Create
        //  Handles the submission of a new category from the form.
        //  If valid, saves it to the database and redirects to Index.
        // ----------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Color")] Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // ----------------------------------------------------------
        //  GET: Categories/Edit/5
        //  Displays the edit form for an existing category.
        //  Returns 404 if the ID is null or not found.
        // ----------------------------------------------------------
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // ----------------------------------------------------------
        //  POST: Categories/Edit/5
        //  Handles updates to an existing category.
        //  Checks for concurrency issues and updates the record.
        // ----------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Color")] Category category)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // ----------------------------------------------------------
        //  GET: Categories/Delete/5
        //  Displays a confirmation view before deleting a category.
        //  If the category has linked entries, offers reassignment
        //  to another existing category (passed via ViewBag.OtherCategories).
        // ----------------------------------------------------------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .Include(c => c.Entries)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            if (category.Entries.Any())
            {
                var otherCategories = _context.Categories
                    .Where(c => c.Id != category.Id)
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList();
                ViewBag.OtherCategories = otherCategories; // Passed to view for reassignment options
            }
            return View(category);
        }

        // ----------------------------------------------------------
        //  POST: Categories/Delete/5
        //  Handles the deletion of a category.
        //  If it contains entries, requires reassignment to another
        //  category before removal. Redirects to Index on success.
        // ----------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, int? newCategoryId)
        {
            var category = await _context.Categories
                .Include(c => c.Entries)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            if (category.Entries.Any())
            {
                if (newCategoryId == null || newCategoryId == id || !_context.Categories.Any(c => c.Id == newCategoryId))
                {
                    var otherCategories = _context.Categories
                        .Where(c => c.Id != category.Id)
                        .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                        .ToList();
                    ViewBag.OtherCategories = otherCategories; // Reassignment options for view
                    ModelState.AddModelError(string.Empty, "Please select a valid category to reassign existing entries.");
                    return View("Delete", category);
                }

                var entriesToReassign = category.Entries.ToList();
                foreach (var entry in entriesToReassign)
                {
                    entry.CategoryId = newCategoryId.Value;
                }
                await _context.SaveChangesAsync();
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ----------------------------------------------------------
        //  PRIVATE METHOD: CategoryExists
        //  Checks whether a category exists in the database by ID.
        // ----------------------------------------------------------
        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}
