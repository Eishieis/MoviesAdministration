using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAdministration.Models;
using MoviesAdministration.Data;

[Authorize(Roles = "administrator")]
public class AudienceRatingsController : Controller
{
    private readonly MovieDbContext _context;

    public AudienceRatingsController(MovieDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.AudienceRatings.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var audiencerating = await _context.AudienceRatings
            .FirstOrDefaultAsync(m => m.Id == id);

        if (audiencerating == null)
        {
            return NotFound();
        }

        return View(audiencerating);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Id,Name,Movies")] AudienceRating audiencerating)
    {
        if (ModelState.IsValid)
        {
            _context.Add(audiencerating);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(audiencerating);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var audiencerating = await _context.AudienceRatings.FindAsync(id);

        if (audiencerating == null)
        {
            return NotFound();
        }

        return View(audiencerating);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Id,Name,Movies")] AudienceRating audiencerating)
    {
        if (id != audiencerating.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(audiencerating);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AudienceRatingExists(audiencerating.Id))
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

        return View(audiencerating);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var audiencerating = await _context.AudienceRatings
            .FirstOrDefaultAsync(m => m.Id == id);

        if (audiencerating == null)
        {
            return NotFound();
        }

        return View(audiencerating);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var audiencerating = await _context.AudienceRatings.FindAsync(id);

        if (audiencerating != null)
        {
            _context.AudienceRatings.Remove(audiencerating);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool AudienceRatingExists(int? id)
    {
        return _context.AudienceRatings.Any(e => e.Id == id);
    }
}