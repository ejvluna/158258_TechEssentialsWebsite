# Tech Essentials Hub

Tech Essentials Hub is an ASP.NET Core MVC web application designed to make everyday technology easier to understand for non-technical users. The site provides simple, accessible explanations of digital concepts, guides, terminology, and product information in a clean, user-friendly layout.

## Overview

This project was created to bridge the digital divide by helping users build confidence with common technology topics such as cybersecurity, data privacy, online safety, digital devices, and everyday computing. Instead of overwhelming visitors with jargon, the application focuses on beginner-friendly content and clear explanations.

## Design Goals

- Accessible learning experience for users with little to no technical background
- Clean and modern responsive interface using Bootstrap
- Searchable educational content with visual cards and detail modals
- Centralized library of tech basics, tutorials, glossary terms, and product references
- Easy-to-maintain MVC architecture with database-backed content

## Features

### Home page
- Welcoming landing page with clear messaging and navigation
- Purpose-focused overview for the platform
- Contact and FAQ sections for user support
- Modern, responsive design with Bootstrap styling and Font Awesome icons

### Tech Basics section
- Browse foundational technology topics
- Search for topics quickly
- Open detailed information in modal pop-ups
- Content includes rich descriptions and media support

### Tutorials section
- Educational guidance for learning core digital skills
- Structured content for practical learning paths

### Product catalog
- Product information organized by category
- Basic CRUD-style management for listings and category associations

### Glossary
- Definitions for common tech terms and concepts
- Organized by category or concept area

### Data persistence
- SQLite database support with Entity Framework Core
- Seeded and managed via model classes and migrations

## Tech Stack

- ASP.NET Core MVC
- .NET 8
- Razor Views
- C#
- Entity Framework Core
- SQLite
- Bootstrap 5
- Font Awesome

## Project Structure

- `Controllers/` - MVC controllers for pages and app logic
- `Models/` - Domain models such as `TechBasics`, `Product`, `Category`, and `GlossaryItem`
- `Views/` - Razor UI files for each page and shared layout
- `Data/` - Database context and data access configuration
- `Migrations/` - EF Core migration history
- `wwwroot/` - Static assets such as CSS, JavaScript, images, and front-end resources
- `Program.cs` - App startup and middleware configuration
- `appsettings.json` - App configuration including database connection strings

## Getting Started

### Prerequisites

- .NET 8 SDK or later
- A code editor such as Visual Studio or VS Code
- SQLite support via the project dependencies

### Install and Run

1. Clone the repository
2. Restore dependencies:
   ```bash
   dotnet restore
   ```
3. Build the application:
   ```bash
   dotnet build
   ```
4. Run the app:
   ```bash
   dotnet run
   ```
5. Open the app in your browser at:
   - `https://localhost:5001`
   - or `http://localhost:5000` depending on your local setup

## Database Configuration

The application uses SQLite through Entity Framework Core. The connection string is configured in `appsettings.json` and the database context is registered in `Program.cs`.

## Notes

This project is a learning-focused web application intended to help users understand technology in a more approachable way. It combines content management, educational resources, and a polished front-end to deliver an engaging digital learning experience.

## License

This project is intended for educational and demonstration purposes.
