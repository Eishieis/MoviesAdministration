using Dapper;
using Microsoft.Data.SqlClient;
using FreshPotatoes.API.Models;

namespace FreshPotatoes.API.Data
{
    public class MovieRepository
    {
        private readonly string _connectionString;

        public MovieRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MovieDatabase")
                ?? throw new InvalidOperationException(
                    "MovieDatabase connection string is missing.");
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<IEnumerable<MovieResponse>> GetAllMoviesAsync()
        {
            using var connection = CreateConnection();

            const string sql = @"
                SELECT
                    m.Id,
                    m.Title,
                    m.Synopsis,
                    g.Name AS Genre,
                    a.Name AS AudienceRating,
                    m.RuntimeHours,
                    m.RuntimeMinutes,
                    m.ReleaseDate,
                    m.ImageBlobName
                FROM Movies m
                LEFT JOIN Genres g ON m.GenreId = g.Id
                LEFT JOIN AudienceRatings a ON m.AudienceRatingId = a.Id
                ORDER BY m.ReleaseDate DESC;";

            return await connection.QueryAsync<MovieResponse>(sql);
        }

        public async Task<MovieResponse?> GetMovieByIdAsync(int id)
        {
            using var connection = CreateConnection();

            const string movieSql = @"
                SELECT
                    m.Id,
                    m.Title,
                    m.Synopsis,
                    g.Name AS Genre,
                    a.Name AS AudienceRating,
                    m.RuntimeHours,
                    m.RuntimeMinutes,
                    m.ReleaseDate,
                    m.ImageBlobName
                FROM Movies m
                LEFT JOIN Genres g ON m.GenreId = g.Id
                LEFT JOIN AudienceRatings a ON m.AudienceRatingId = a.Id
                WHERE m.Id = @Id;";

            var movie = await connection.QuerySingleOrDefaultAsync<MovieResponse>(
                movieSql, new { Id = id });

            if (movie == null)
            {
                return null;
            }

            const string reviewSql = @"
                SELECT
                    r.Id,
                    r.MovieId,
                    u.Name AS CreatorName,
                    r.Rating,
                    r.ReviewText,
                    r.PublishedAtUtc
                FROM MovieReviews r
                LEFT JOIN UserSnapshot u
                    ON r.CriticId = u.Auth0UserId
                WHERE r.MovieId = @MovieId
                    AND r.IsPublished = 1
                ORDER BY r.PublishedAtUtc DESC;";

            var reviews = await connection.QueryAsync<MovieReviewResponse>(
                reviewSql, new { MovieId = id });

            movie.PublishedReviews = reviews.ToList();

            return movie;
        }
    }
}