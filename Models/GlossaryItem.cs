// Import necessary namespaces for data annotations and database schema configuration
using System.ComponentModel.DataAnnotations; // Provides attributes for data validation and database schema
using System.ComponentModel.DataAnnotations.Schema; // Provides attributes for database schema configuration

namespace A2Website.Models
{
    // Class representing the GlossaryItem entity in the database. Each entity will contain a term, definition, and category. It will be used to populate the Glossary page.
    public class GlossaryItem
    {
        // Primary key for the GlossaryItem entity.
        public int Id { get; set; }

        // The term or word being defined.
        public string Term { get; set; }

        // The definition of the term.
        public string Definition { get; set; }

        // The category to which the term belongs.
        public string Category { get; set; }

    }
}
