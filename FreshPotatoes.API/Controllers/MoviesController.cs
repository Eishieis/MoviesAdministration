using Microsoft.AspNetCore.Mvc;
using FreshPotatoes.API.Data;

namespace FreshPotatoes.API.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MoviesController : ControllerBase
    {
        private readonly MovieRepository _repository;

        public MoviesController(MovieRepository repository)
        {
            _repository = repository;
        }

        // GET: api/movies
        [HttpGet]
        public async Task<IActionResult> GetAllMovies()
        {
            var movies = await _repository.GetAllMoviesAsync();

            return Ok(movies);
        }

        // GET: api/movies/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMovieById(int id)
        {
            var movie = await _repository.GetMovieByIdAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            return Ok(movie);
        }
    }
}