// This file contains the model classes for the TechBasics and SubTopic entities. These classes define the structure of the database tables for these entities and establish the relationships between them (e.g. A topic can have multiple subtopics).

// Import necessary namespaces for data annotations and database schema configuration
using System.Collections.Generic; // Provides the ICollection<T> interface
using System.ComponentModel.DataAnnotations; // Provides attributes for data validation and database schema
using System.ComponentModel.DataAnnotations.Schema; // Provides attributes for database schema configuration

// Specify the namespace for the class to be in (e.g. so you can use it in other files)
namespace A2Website.Models
{
    // Class representing the TechBasics entity in the database. Each entity will contain a topic, description, content, and image path. It will be used to populate the TechBasics page.
    public class TechBasics
    {
        // Primary key for the TechBasics entity.
        public int Id { get; set; }

        // The topic of the TechBasics entry.
        public string Topic { get; set; }

        // A brief description of the TechBasics entry.
        public string Description { get; set; }

        // The detailed content of the Topic entry which will include subtopics.
        public string Content { get; set; }

        // Property to store the image file path. Initialize to a default name at the default images directory.
        public string ImagePath { get; set; } = "images/default.jpg";


        // FOR FUTURE USE: A collection of SubTopic entities related to this TechBasics entry.
        // This establishes a one-to-many relationship where one TechBasics entry can have many SubTopics.
        public ICollection<SubTopic> SubTopics { get; set; } = new List<SubTopic>();
    }

    // This class represents the SubTopic entity in the database.
    public class SubTopic
    {
        // Primary key for the SubTopic entity.
        public int Id { get; set; }

        // The title of the SubTopic entry.
        public string Title { get; set; }

        // The detailed content of the SubTopic entry.
        public string Content { get; set; } // HTML content for the subtopic


        // Foreign key to associate this SubTopic with a specific TechBasics topic.
        // This establishes the many-to-one side of the relationship.
        public int TechBasicsId { get; set; }

        // Navigation property to the related TechBasics entity.
        // This allows for easy access to the parent TechBasics entry from a SubTopic.
        [ForeignKey("TechBasicsId")]
        public TechBasics TechBasics { get; set; }
    }
}
