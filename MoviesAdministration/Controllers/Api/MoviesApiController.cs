
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAdministration.Data;

namespace MoviesAdministration.Controllers.Api
{
    
    [ApiController]
    [Route("api/movies")]
    [Authorize(Roles = "administrator,critic")]
    public class MoviesApiController : ControllerBase
    {
        private readonly MovieDbContext _context;

        // Initializes the database context.
        public MoviesApiController(MovieDbContext context)
        {
            _context = context;
        }

        // GET: api/movies
        // Retrieves all movies from the database.
        [HttpGet]
        public async Task<IActionResult> GetAllMovies()
        {
            // Retrieves movie details without tracking changes.
            var movies = await _context.Movies
                .AsNoTracking()
                .Select(m => new
                {
                    m.Id,
                    m.Title,
                    m.Synopsis,

                    // Gets the genre name.
                    Genre = m.Genre != null ? m.Genre.Name : null,

                    // Gets the audience rating name.
                    AudienceRating = m.AudienceRating != null
                        ? m.AudienceRating.Name : null,

                    m.RuntimeHours,
                    m.RuntimeMinutes,
                    m.ReleaseDate,
                    m.ImageBlobName
                })
                .ToListAsync();

            // Returns the movie list as JSON.
            return Ok(movies);
        }
    }
}
