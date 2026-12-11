
using Microsoft.AspNetCore.Mvc;
using FreshPotatoes.API.Data;
using MoviesAdministration.Services;
using System.Threading;

namespace FreshPotatoes.API.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MoviesController : ControllerBase
    {
        private readonly MovieRepository _repository;
        private readonly BlobStorageService _blobStorage;

        public MoviesController(
            MovieRepository repository,
            BlobStorageService blobStorage)
        {
            _repository = repository;
            _blobStorage = blobStorage;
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

        // GET: api/movies/image/filename.jpg
        [HttpGet("image/{blobName}")]
        public async Task<IActionResult> GetMovieImage(
            string blobName,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(blobName) ||
                blobName.Contains('/') ||
                blobName.Contains('\\'))
            {
                return BadRequest();
            }

            var image = await _blobStorage.DownloadAsync(
                blobName,
                cancellationToken);

            if (image == null)
            {
                return NotFound();
            }

            return File(
                image.Content,
                image.Details.ContentType ?? "application/octet-stream");
        }
    }
}
