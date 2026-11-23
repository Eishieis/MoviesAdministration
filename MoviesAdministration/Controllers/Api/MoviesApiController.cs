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

        public MoviesApiController(MovieDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMovies()
        {
            var movies = await _context.Movies
                .AsNoTracking()
                .Select(m => new
                {
                    m.Id,
                    m.Title,
                    m.Synopsis,
                    Genre = m.Genre != null ? m.Genre.Name : null,
                    AudienceRating = m.AudienceRating != null
                        ? m.AudienceRating.Name : null,
                    m.RuntimeHours,
                    m.RuntimeMinutes,
                    m.ReleaseDate,
                    m.ImageBlobName
                })
                .ToListAsync();

            return Ok(movies);
        }
    }
}