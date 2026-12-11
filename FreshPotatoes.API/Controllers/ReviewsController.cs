
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAdministration.Data;

namespace FreshPotatoes.API.Controllers
{
    [ApiController]
    [Route("api/movies/{movieId:int}/reviews")]
    public class ReviewsController : ControllerBase
    {
        private readonly MovieDbContext _context;

        public ReviewsController(MovieDbContext context)
        {
            _context = context;
        }

        // GET: api/movies/1/reviews
        [HttpGet]
        public async Task<IActionResult> GetPublishedReviews(int movieId)
        {
            var movieExists = await _context.Movies
                .AnyAsync(m => m.Id == movieId);

            if (!movieExists)
            {
                return NotFound("Movie not found.");
            }

            var reviews = await _context.MovieReviews
                .Where(r => r.MovieId == movieId && r.IsPublished)
                .OrderByDescending(r => r.PublishedAtUtc)
                .Select(r => new
                {
                    r.Id,
                    r.MovieId,
                    CriticName = _context.UserSnapshots
                        .Where(u => u.Auth0UserId == r.CriticId)
                        .Select(u => u.Name)
                        .FirstOrDefault() ?? "Unknown Critic",
                    r.Rating,
                    r.ReviewText,
                    r.PublishedAtUtc
                })
                .ToListAsync();

            return Ok(reviews);
        }
    }
}
