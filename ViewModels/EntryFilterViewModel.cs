// ==========================================================
//  PROJECT: FinanceApp
//  FILE: EntryFilterViewModel.cs
//  DESCRIPTION:
//  ViewModel used for filtering and displaying financial entries
//  on the main dashboard. Contains filter parameters such as date
//  range, category, search term, and display limit, as well as
//  the filtered entry list and category dropdown data.
// ==========================================================

namespace FinanceApp.ViewModels
{
    public class EntryFilterViewModel
    {
        // ----------------------------------------------------------
        //  ENTRIES
        //  The list of financial entries to be displayed after applying
        //  the selected filters (search, date, category, etc.).
        // ----------------------------------------------------------
        public IEnumerable<Entry> Entries { get; set; } = Enumerable.Empty<Entry>();

        // ----------------------------------------------------------
        //  CATEGORIES
        //  List of available categories for dropdown filter selection
        //  in the dashboard view.
        // ----------------------------------------------------------
        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();

        // ----------------------------------------------------------
        //  SEARCH
        //  Optional search term for filtering entries by description text.
        // ----------------------------------------------------------
        public string? Search { get; set; }

        // ----------------------------------------------------------
        //  FROM DATE
        //  Optional filter defining the start date of the period.
        // ----------------------------------------------------------
        public DateTime? FromDate { get; set; }

        // ----------------------------------------------------------
        //  TO DATE
        //  Optional filter defining the end date of the period.
        // ----------------------------------------------------------
        public DateTime? ToDate { get; set; }

        // ----------------------------------------------------------
        //  CATEGORY ID
        //  Selected category filter; only entries belonging to this
        //  category will be displayed.
        // ----------------------------------------------------------
        public int? CategoryId { get; set; }

        // ----------------------------------------------------------
        //  TYPE FILTER
        //  Determines whether to show all entries, only income,
        //  or only expenses. Expected values: "income", "expense", or null.
        // ----------------------------------------------------------
        public string? TypeFilter { get; set; }

        // ----------------------------------------------------------
        //  SHOW
        //  Controls how many entries are displayed at once.
        //  Possible values: "10", "50", or "all". Defaults to "10".
        // ----------------------------------------------------------
        public string Show { get; set; } = "10";
    }
}
