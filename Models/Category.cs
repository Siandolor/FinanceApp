// ==========================================================
//  PROJECT: FinanceApp
//  FILE: Category.cs
//  DESCRIPTION:
//  Model representing a financial category used for grouping
//  income and expense entries. Includes validation rules for
//  name and color, as well as relationship mapping to entries.
// ==========================================================

namespace FinanceApp.Models
{
    public class Category
    {
        // ----------------------------------------------------------
        //  PRIMARY KEY
        //  Unique identifier for each category.
        // ----------------------------------------------------------
        public int Id { get; set; }

        // ----------------------------------------------------------
        //  NAME
        //  The display name of the category.
        //  Required, with a maximum length of 50 characters.
        // ----------------------------------------------------------
        [Required]
        [StringLength(50, ErrorMessage = "The name may be up to 50 characters long.")]
        public string Name { get; set; } = string.Empty;

        // ----------------------------------------------------------
        //  COLOR
        //  Hex color code used for visualization (e.g., charts, UI).
        //  Defaults to black (#000000) if no value is provided.
        //  Automatically ensures the "#" prefix and lowercase format.
        // ----------------------------------------------------------
        private string _color = "#000000";

        [Required]
        [RegularExpression("^#?[0-9A-Fa-f]{6}$", ErrorMessage = "Please enter a valid hex color (e.g. #ff0000).")]
        public string Color
        {
            get => _color;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _color = "#000000"; // Default fallback color
                }
                else
                {
                    if (!value.StartsWith("#"))
                        value = "#" + value;

                    _color = value.ToLowerInvariant();
                }
            }
        }

        // ----------------------------------------------------------
        //  NAVIGATION PROPERTY
        //  Collection of related entries belonging to this category.
        // ----------------------------------------------------------
        public ICollection<Entry> Entries { get; set; } = new List<Entry>();
    }
}
