// ==========================================================
//  PROJECT: FinanceApp
//  FILE: EntriesController.cs
//  DESCRIPTION:
//  Controller for managing financial entries, including
//  creation, editing, deletion, and category assignment.
//  Handles both income and expense records.
// ==========================================================

namespace FinanceApp.Controllers
{
    public class EntriesController : Controller
    {
        private readonly AppDbContext _context;

        // ----------------------------------------------------------
        //  CONSTRUCTOR
        //  Injects the database context for accessing Entry data.
        // ----------------------------------------------------------
        public EntriesController(AppDbContext context)
        {
            _context = context;
        }

        // ----------------------------------------------------------
        //  GET: Entries/Details/5
        //  Displays detailed information about a specific entry,
        //  including its related category. Returns 404 if not found.
        // ----------------------------------------------------------
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entry = await _context.Entries
                .Include(e => e.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (entry == null)
            {
                return NotFound();
            }

            return View(entry);
        }

        // ----------------------------------------------------------
        //  GET: Entries/Create
        //  Displays the form for creating a new entry and populates
        //  the category dropdown (ViewBag.CategoryId) for selection.
        // ----------------------------------------------------------
        public IActionResult Create()
        {
            PopulateCategoriesDropDownList();
            return View();
        }

        // ----------------------------------------------------------
        //  POST: Entries/Create
        //  Handles submission of a new entry. If valid, saves it
        //  to the database and redirects to the Home/Index view.
        //  If invalid, reloads the form with the selected category.
        // ----------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Amount,Date,Description,IsIncome,CategoryId")] Entry entry)
        {
            if (ModelState.IsValid)
            {
                _context.Add(entry);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            PopulateCategoriesDropDownList(entry.CategoryId);
            return View(entry);
        }

        // ----------------------------------------------------------
        //  GET: Entries/Edit/5
        //  Loads the edit form for an existing entry. Populates
        //  category dropdown (ViewBag.CategoryId) with the current
        //  category pre-selected. Returns 404 if not found.
        // ----------------------------------------------------------
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var entry = await _context.Entries.FindAsync(id);
            if (entry == null)
            {
                return NotFound();
            }
            PopulateCategoriesDropDownList(entry.CategoryId);
            return View(entry);
        }

        // ----------------------------------------------------------
        //  POST: Entries/Edit/5
        //  Updates an existing entry. Checks for concurrency issues
        //  and redirects to Home/Index on success. Reloads category
        //  dropdown if validation fails.
        // ----------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Amount,Date,Description,IsIncome,CategoryId")] Entry entry)
        {
            if (id != entry.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(entry);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EntryExists(entry.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Index", "Home");
            }
            PopulateCategoriesDropDownList(entry.CategoryId);
            return View(entry);
        }

        // ----------------------------------------------------------
        //  GET: Entries/Delete/5
        //  Displays a confirmation view for deleting an entry.
        //  Includes related category information.
        // ----------------------------------------------------------
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var entry = await _context.Entries
                .Include(e => e.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (entry == null)
            {
                return NotFound();
            }

            return View(entry);
        }

        // ----------------------------------------------------------
        //  POST: Entries/Delete/5
        //  Confirms and executes the deletion of an entry.
        //  Redirects to Home/Index after successful removal.
        // ----------------------------------------------------------
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var entry = await _context.Entries.FindAsync(id);
            if (entry != null)
            {
                _context.Entries.Remove(entry);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Home");
        }

        // ----------------------------------------------------------
        //  PRIVATE METHOD: EntryExists
        //  Checks if an entry with the given ID exists in the database.
        // ----------------------------------------------------------
        private bool EntryExists(int id)
        {
            return _context.Entries.Any(e => e.Id == id);
        }

        // ----------------------------------------------------------
        //  PRIVATE METHOD: PopulateCategoriesDropDownList
        //  Populates a dropdown list of categories (ordered by name)
        //  and assigns it to ViewBag.CategoryId for use in the view.
        // ----------------------------------------------------------
        private void PopulateCategoriesDropDownList(object? selectedCategory = null)
        {
            var categoriesQuery = from c in _context.Categories
                                  orderby c.Name
                                  select c;
            ViewBag.CategoryId = new SelectList(categoriesQuery.AsNoTracking(), "Id", "Name", selectedCategory);
        }
    }
}
