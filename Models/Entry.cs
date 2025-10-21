// ==========================================================
//  PROJECT: FinanceApp
//  FILE: Entry.cs
//  DESCRIPTION:
//  Model representing a single financial transaction,
//  including amount, date, description, income/expense flag,
//  and category association. Implements validation logic to
//  prevent invalid data entries (e.g., future dates).
// ==========================================================

namespace FinanceApp.Models
{
    public class Entry : IValidatableObject
    {
        // ----------------------------------------------------------
        //  PRIMARY KEY
        //  Unique identifier for each financial entry.
        // ----------------------------------------------------------
        public int Id { get; set; }

        // ----------------------------------------------------------
        //  AMOUNT
        //  Monetary value of the transaction.
        //  Must be greater than 0. Stored as decimal(18,2).
        // ----------------------------------------------------------
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "The amount must be greater than 0.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        // ----------------------------------------------------------
        //  DATE
        //  The date of the transaction (income or expense).
        //  Must not be a future date (validated below).
        // ----------------------------------------------------------
        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        // ----------------------------------------------------------
        //  DESCRIPTION
        //  Optional description or note for the entry.
        //  Maximum length: 100 characters.
        // ----------------------------------------------------------
        [StringLength(100, ErrorMessage = "The description may be up to 100 characters long.")]
        public string? Description { get; set; }

        // ----------------------------------------------------------
        //  IS INCOME
        //  Boolean flag indicating whether this entry is an income (true)
        //  or an expense (false). Required for classification.
        // ----------------------------------------------------------
        [Required]
        public bool IsIncome { get; set; }

        // ----------------------------------------------------------
        //  CATEGORY ID
        //  Foreign key referencing the related category.
        // ----------------------------------------------------------
        [Required]
        public int CategoryId { get; set; }

        // ----------------------------------------------------------
        //  NAVIGATION PROPERTY
        //  Reference to the related Category entity.
        // ----------------------------------------------------------
        public Category? Category { get; set; }
        
        // ----------------------------------------------------------
        //  CUSTOM VALIDATION
        //  Ensures that the date of the entry is not set in the future.
        // ----------------------------------------------------------
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Date.Date > DateTime.Today)
            {
                yield return new ValidationResult(
                    "The date cannot be set in the future.", new[] { nameof(Date) });
            }
        }
    }
}
