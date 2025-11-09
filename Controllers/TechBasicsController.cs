// Controler logic to handle CRUD operations on the TechBasics model (entity) in the application.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using A2Website.Data;
using A2Website.Models;

namespace A2Website.Controllers
{
    // Controller class is used to handle requests for the TechBasics entity.
    public class TechBasicsController : Controller
    {
        private readonly ApplicationDbContext _context;
        // Constructor to initialize the database context
        public TechBasicsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TechBasics
        public async Task<IActionResult> Index()
        {
            return View(await _context.TechBasics.ToListAsync());
        }

        // GET: TechBasics/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var techBasics = await _context.TechBasics
                .FirstOrDefaultAsync(m => m.Id == id);
            if (techBasics == null)
            {
                return NotFound();
            }

            return View(techBasics);
        }

        // GET: TechBasics/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TechBasics/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        // EXPLAIN! Method to create a new TechBasics entity in the database
        public async Task<IActionResult> Create([Bind("Id,Topic,Description,Content,ImagePath")] TechBasics techBasics, IFormFile imageFile)
        {
            // Check if the model state is valid
            if (ModelState.IsValid)
            {
                // Check if an image file is provided and has content
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Define the path to save the image in the wwwroot/images directory
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", imageFile.FileName);

                    // Save the image to the specified path
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    // Set the ImagePath property to the relative path of the saved image
                    techBasics.ImagePath = "/images/" + imageFile.FileName;
                }
                // If no image file is provided and ImagePath is not set, use a default image
                else if (string.IsNullOrEmpty(techBasics.ImagePath))
                {
                    techBasics.ImagePath = "/images/default.png"; // Set default image path if none is provided
                }
                // Add the TechBasics entity to the context and save changes to the database
                _context.Add(techBasics);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // If the model state is not valid, then return the view with the current TechBasics entity
            return View(techBasics);
        }

        // GET: TechBasics/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var techBasics = await _context.TechBasics.FindAsync(id);
            if (techBasics == null)
            {
                return NotFound();
            }
            return View(techBasics);
        }

        // POST: TechBasics/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        // Method to edit an existing TechBasics entity in the database
        public async Task<IActionResult> Edit(int id, [Bind("Id,Topic,Description,Content,ImagePath")] TechBasics techBasics, IFormFile imageFile)
        {
            // Check if the provided ID matches the TechBasics entity's ID
            if (id != techBasics.Id)
            {
                return NotFound();
            }
            // Check if the model state is valid
            if (ModelState.IsValid)
            {
                try
                {
                    // Check if an image file is provided and has content
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        // Define the path to save the image in the wwwroot/images directory
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", imageFile.FileName);

                        // Save the image to the specified path
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        // Set the ImagePath property to the relative path of the saved image
                        techBasics.ImagePath = "/images/" + imageFile.FileName;
                    }
                    else if (string.IsNullOrEmpty(techBasics.ImagePath))
                    {
                        techBasics.ImagePath = "/images/default.png"; // Set default image path if none is provided
                    }
                    else
                    {
                        // Preserve the existing ImagePath if no new image is uploaded
                        _context.Entry(techBasics).Property(x => x.ImagePath).IsModified = false;
                    }
                    // Update the TechBasics entity in the context and save changes to the database
                    _context.Update(techBasics);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Check if the TechBasics entity still exists in the database
                    if (!TechBasicsExists(techBasics.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                // Redirect to the Index action after successful update
                return RedirectToAction(nameof(Index));
            }
            // If the model state is not valid, return the view with the current TechBasics entity
            return View(techBasics);
        }

        // GET: TechBasics/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var techBasics = await _context.TechBasics
                .FirstOrDefaultAsync(m => m.Id == id);
            if (techBasics == null)
            {
                return NotFound();
            }

            return View(techBasics);
        }

        // POST: TechBasics/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var techBasics = await _context.TechBasics.FindAsync(id);
            if (techBasics != null)
            {
                _context.TechBasics.Remove(techBasics);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TechBasicsExists(int id)
        {
            return _context.TechBasics.Any(e => e.Id == id);
        }
    }
}
