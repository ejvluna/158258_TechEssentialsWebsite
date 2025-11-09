using System.ComponentModel.DataAnnotations; // Required for the Key attribute
using System.ComponentModel.DataAnnotations.Schema;

namespace A2Website.Models
{
    public class Category
    {
        [Key] // Explicitly defining the primary key
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty; // This is a non-nullable property

        //public ICollection<Product>? Products { get; set; } // This is a nullable property

        // ? indicates to the compiler that this property is nullable. This means that the Products property can be null if there are no products associated with the category.

        // Note: This property represents a collection of Product objects associated with a particular Category. By convention, Entity Framework will recognize this property as a navigation property and create a foreign key relationship between the Category and Product tables in the database. So, even though the foreign key is not explicitly defined in the 'Category' class, it is still present and established through the Products navigation property in the Category class and the CategoryID property in the Product class.
    }
}
