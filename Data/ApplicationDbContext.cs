// This file contains the database context for the application. It is used to interact with the database using Entity Framework Core. The ApplicationDbContext class inherits from DbContext and provides DbSet properties for the entities that will be used in the application. These properties represent database tables and allow for querying and manipulating data using LINQ queries.

// Import necessary namespaces.
using Microsoft.EntityFrameworkCore;
using A2Website.Models; 

namespace A2Website.Data
{
    // This class represents the database context for the application.
    // It is used to interact with the database using Entity Framework Core.
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        // Add the DbSet properties for the entities that will be used in the application.
        public DbSet<Product> Product { get; set; } = default!;
        public DbSet<Category> Category { get; set; } = default!;
        public DbSet<TechBasics> TechBasics { get; set; }
        public DbSet<SubTopic> SubTopics { get; set; }
        public DbSet<Tutorial> Tutorials { get; set; }
        public DbSet<GlossaryItem> GlossaryItems { get; set; }
    }
}
