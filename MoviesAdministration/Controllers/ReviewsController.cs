using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAdministration.Data;
using MoviesAdministration.Models;
using MoviesAdministration.ViewModels;
using System.Security.Claims;

namespace MoviesAdministration.Controllers
{
    [Authorize(Roles = "critic")]
    public class ReviewsController : Controller
    {
        private readonly MovieDbContext _context;

        public ReviewsController(MovieDbContext context)
        {
            _context = context;
        }

        private string? GetCriticId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;
        }

        // View only the current critic's reviews.
        public async Task<IActionResult> Index()
        {
            var criticId = GetCriticId();

            if (string.IsNullOrEmpty(criticId))
            {
                return Forbid();
            }

            var reviews = await _context.MovieReviews
                .Include(r => r.Movie)
                .Where(r => r.CriticId == criticId)
                .OrderByDescending(r => r.CreatedAtUtc)
                .ToListAsync();

            return View(reviews);
        }

        // Display the create review form.
        public async Task<IActionResult> Create(int movieId)
        {
            var criticId = GetCriticId();

            if (string.IsNullOrEmpty(criticId))
            {
                return Forbid();
            }

            var movie = await _context.Movies.FindAsync(movieId);

            if (movie == null)
            {
                return NotFound();
            }

            var existingReview = await _context.MovieReviews
                .AnyAsync(r =>
                    r.MovieId == movieId &&
                    r.CriticId == criticId);

            if (existingReview)
            {
                return Conflict("You have already reviewed this movie.");
            }

            ViewBag.MovieTitle = movie.Title;

            return View(new ReviewFormViewModel
            {
                MovieId = movieId
            });
        }

        // Save a new draft review.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewFormViewModel model)
        {
            var criticId = GetCriticId();

            if (string.IsNullOrEmpty(criticId))
            {
                return Forbid();
            }

            var movie = await _context.Movies.FindAsync(model.MovieId);

            if (movie == null)
            {
                return NotFound();
            }

            ViewBag.MovieTitle = movie.Title;

            var existingReview = await _context.MovieReviews
                .AnyAsync(r =>
                    r.MovieId == model.MovieId &&
                    r.CriticId == criticId);

            if (existingReview)
            {
                ModelState.AddModelError(
                    "",
                    "You have already reviewed this movie.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var review = new MovieReview
            {
                MovieId = model.MovieId,
                CriticId = criticId,
                Rating = model.Rating,
                ReviewText = model.ReviewText,
                IsPublished = false,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.MovieReviews.Add(review);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Display the edit form for an existing draft.
        public async Task<IActionResult> Edit(int id)
        {
            var criticId = GetCriticId();

            if (string.IsNullOrEmpty(criticId))
            {
                return Forbid();
            }

            var review = await _context.MovieReviews
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.CriticId == criticId);

            if (review == null)
            {
                return NotFound();
            }

            if (review.IsPublished)
            {
                return Forbid();
            }

            ViewBag.MovieTitle = review.Movie?.Title;

            return View(new ReviewFormViewModel
            {
                MovieId = review.MovieId,
                Rating = review.Rating,
                ReviewText = review.ReviewText
            });
        }

        // Update an existing draft.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ReviewFormViewModel model)
        {
            var criticId = GetCriticId();

            if (string.IsNullOrEmpty(criticId))
            {
                return Forbid();
            }

            var review = await _context.MovieReviews
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.CriticId == criticId);

            if (review == null)
            {
                return NotFound();
            }

            if (review.IsPublished)
            {
                return Forbid();
            }

            ViewBag.MovieTitle = review.Movie?.Title;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            review.Rating = model.Rating;
            review.ReviewText = model.ReviewText;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Display delete confirmation.
        public async Task<IActionResult> Delete(int id)
        {
            var criticId = GetCriticId();

            if (string.IsNullOrEmpty(criticId))
            {
                return Forbid();
            }

            var review = await _context.MovieReviews
                .Include(r => r.Movie)
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.CriticId == criticId);

            if (review == null)
            {
                return NotFound();
            }

            if (review.IsPublished)
            {
                return Forbid();
            }

            return View(review);
        }

        // Delete an existing draft.
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var criticId = GetCriticId();

            if (string.IsNullOrEmpty(criticId))
            {
                return Forbid();
            }

            var review = await _context.MovieReviews
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.CriticId == criticId);

            if (review == null)
            {
                return NotFound();
            }

            if (review.IsPublished)
            {
                return Forbid();
            }

            _context.MovieReviews.Remove(review);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Publish an existing draft.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Publish(int id)
        {
            var criticId = GetCriticId();

            if (string.IsNullOrEmpty(criticId))
            {
                return Forbid();
            }

            var review = await _context.MovieReviews
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.CriticId == criticId);

            if (review == null)
            {
                return NotFound();
            }

            if (review.IsPublished)
            {
                return Forbid();
            }

            review.IsPublished = true;
            review.PublishedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}