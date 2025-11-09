// Controler logic to handle CRUD operations on the GlossaryItem model (entity) in the application.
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
    public class GlossaryItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GlossaryItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: GlossaryItems
        public async Task<IActionResult> Index()
        {
            return View(await _context.GlossaryItems.ToListAsync());
        }

        // GET: GlossaryItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var glossaryItem = await _context.GlossaryItems
                .FirstOrDefaultAsync(m => m.Id == id);
            if (glossaryItem == null)
            {
                return NotFound();
            }

            return View(glossaryItem);
        }

        // GET: GlossaryItems/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: GlossaryItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Term,Definition,Category")] GlossaryItem glossaryItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(glossaryItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(glossaryItem);
        }

        // GET: GlossaryItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var glossaryItem = await _context.GlossaryItems.FindAsync(id);
            if (glossaryItem == null)
            {
                return NotFound();
            }
            return View(glossaryItem);
        }

        // POST: GlossaryItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Term,Definition,Category")] GlossaryItem glossaryItem)
        {
            if (id != glossaryItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(glossaryItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GlossaryItemExists(glossaryItem.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(glossaryItem);
        }

        // GET: GlossaryItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var glossaryItem = await _context.GlossaryItems
                .FirstOrDefaultAsync(m => m.Id == id);
            if (glossaryItem == null)
            {
                return NotFound();
            }

            return View(glossaryItem);
        }

        // POST: GlossaryItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var glossaryItem = await _context.GlossaryItems.FindAsync(id);
            if (glossaryItem != null)
            {
                _context.GlossaryItems.Remove(glossaryItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GlossaryItemExists(int id)
        {
            return _context.GlossaryItems.Any(e => e.Id == id);
        }
    }
}
