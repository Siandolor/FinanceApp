// ==========================================================
//  PROJECT: FinanceApp
//  FILE: StatsViewModel.cs
//  DESCRIPTION:
//  ViewModel for displaying statistical summaries of financial data.
//  Includes total and filtered statistics for income and expenses,
//  average values, top entries, and optional filtering parameters
//  such as date range and category selection.
// ==========================================================

namespace FinanceApp.ViewModels
{
    public class StatsViewModel
    {
        // ----------------------------------------------------------
        //  TOTAL STATISTICS (ALL ENTRIES)
        // ----------------------------------------------------------

        // Number of all income entries
        public int TotalIncomeCount { get; set; }

        // Number of all expense entries
        public int TotalExpenseCount { get; set; }

        // Sum of all income amounts
        public decimal TotalIncomeSum { get; set; }

        // Sum of all expense amounts
        public decimal TotalExpenseSum { get; set; }

        // Average income amount across all entries
        public decimal AverageIncome { get; set; }

        // Average expense amount across all entries
        public decimal AverageExpense { get; set; }


        // ----------------------------------------------------------
        //  FILTERED STATISTICS (APPLYING DATE/CATEGORY FILTERS)
        // ----------------------------------------------------------

        // Number of income entries after applying filters
        public int FilterIncomeCount { get; set; }

        // Number of expense entries after applying filters
        public int FilterExpenseCount { get; set; }

        // Sum of income amounts after applying filters
        public decimal FilterIncomeSum { get; set; }

        // Sum of expense amounts after applying filters
        public decimal FilterExpenseSum { get; set; }

        // Average income value for filtered results
        public decimal FilterAverageIncome { get; set; }

        // Average expense value for filtered results
        public decimal FilterAverageExpense { get; set; }


        // ----------------------------------------------------------
        //  ADDITIONAL DATA
        // ----------------------------------------------------------

        // List of top (highest-value) entries by amount
        public IEnumerable<Entry> TopEntries { get; set; } = Enumerable.Empty<Entry>();

        // Dropdown list of categories for filtering options in the view
        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();


        // ----------------------------------------------------------
        //  FILTER PARAMETERS
        // ----------------------------------------------------------

        // Start date for filtered statistics
        public DateTime? FromDate { get; set; }

        // End date for filtered statistics
        public DateTime? ToDate { get; set; }

        // Selected category for filtering (optional)
        public int? CategoryId { get; set; }
    }
}
