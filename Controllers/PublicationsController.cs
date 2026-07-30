using LMSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSystem.Controllers
{
    public class PublicationsController : Controller
    {
        private readonly LibraryContext _context;

        public PublicationsController(LibraryContext context)
        {
            _context = context;
        }

        // ================= INDEX =================

        public async Task<IActionResult> Index(string type, string? searchString, int pageNumber = 1)
        {
            if (string.IsNullOrEmpty(type))
                return BadRequest();

            if (!Enum.TryParse(type, true, out PublicationType publicationType))
                return NotFound();

            ViewData["CurrentType"] = type;
            ViewData["CurrentFilter"] = searchString;

            var publications = _context.Publications
                .Where(p => p.Type == publicationType)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                publications = publications.Where(p =>
                    p.Title!.Contains(searchString) ||
                    p.Publisher!.Contains(searchString));
            }

            int pageSize = 5;

            int totalItems = await publications.CountAsync();

            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var items = await publications
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewData["PageNumber"] = pageNumber;
            ViewData["TotalPages"] = totalPages;

            return View(items);
        }

        // ================= CREATE =================

        public IActionResult Create(string type)
        {
            ViewData["CurrentType"] = type;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Publication publication)
        {
            if (ModelState.IsValid)
            {
                _context.Publications.Add(publication);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index),
                    new { type = publication.Type.ToString() });
            }

            ViewData["CurrentType"] = publication.Type.ToString();

            return View(publication);
        }
        // ================= EDIT =================

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var publication = await _context.Publications.FindAsync(id);

            if (publication == null)
                return NotFound();

            ViewData["CurrentType"] = publication.Type.ToString();

            return View(publication);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Publication publication)
        {
            if (id != publication.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(publication);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Publications.Any(p => p.Id == publication.Id))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index),
                    new { type = publication.Type.ToString() });
            }

            ViewData["CurrentType"] = publication.Type.ToString();

            return View(publication);
        }
        // ================= DELETE =================

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var publication = await _context.Publications
                .FirstOrDefaultAsync(p => p.Id == id);

            if (publication == null)
                return NotFound();

            return View(publication);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var publication = await _context.Publications.FindAsync(id);

            if (publication != null)
            {
                _context.Publications.Remove(publication);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index),
                    new { type = publication.Type.ToString() });
            }

            return RedirectToAction(nameof(Index),
                new { type = "Newspaper" });
        }
    }
}