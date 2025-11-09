// Import necessary namespaces for data annotations and database schema configuration
using System.ComponentModel.DataAnnotations; // Provides attributes for data validation and database schema
using System.ComponentModel.DataAnnotations.Schema; // Provides attributes for database schema configuration

namespace A2Website.Models
{
    // Class representing the Tutorial entity in the database. Each entity will contain a title, description, video URL, and category. It will be used to populate the Tutorials page.
    public class Tutorial
    {
        // Primary key for the Tutorial entity.
        public int Id { get; set; }

        // The title of the topic of the tutorial.
        public string Title { get; set; }

        // A brief description of the tutorials topic.
        public string Description { get; set; }

        // The URL to the video tutorial on YouTube.
        public string VideoUrl { get; set; }

        // Added this to denote which category the tutorial belongs to.
        public string Category { get; set; }

    }
}
