
namespace FreshPotatoes.API.Models
{
    public class MovieResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Synopsis { get; set; } = string.Empty;
        public string? Genre { get; set; }
        public string? AudienceRating { get; set; }
        public int RuntimeHours { get; set; }
        public int RuntimeMinutes { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? ImageBlobName { get; set; }

        public double AverageCriticScore { get; set; }

        public List<MovieReviewResponse> PublishedReviews { get; set; }
            = new List<MovieReviewResponse>();
    }
}
