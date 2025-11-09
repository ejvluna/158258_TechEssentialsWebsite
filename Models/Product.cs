// Import necessary namespaces for data annotations
using System.ComponentModel.DataAnnotations; // Provides attributes for data validation and database schema
using System.ComponentModel.DataAnnotations.Schema; // Provides attributes for database schema configuration
// Import necesary namespace for ??? 
namespace A2Website.Models
{
    public class Product
    {
        [Key] // Explicitly defining the primary key
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty; // Indicates this is a non-nullable property

        public decimal Price { get; set; } // This is a nullable property

        public string? Description { get; set; } = string.Empty; // Indicates this is a non-nullable property

        [ForeignKey("CategoryID")]
        public int? CategoryID { get; set; } // This is a nullable foreign key property

        public Category? Category { get; set; } // This is the navigation property. Setting it as nullable to allow for the possibility of a product not being associated with a category.

        // Note: The ForeignKey attribute is used to specify the foreign key property for the navigation property.
    }
}

