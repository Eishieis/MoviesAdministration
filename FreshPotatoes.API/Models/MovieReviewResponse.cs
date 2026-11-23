namespace FreshPotatoes.API.Models
{
    public class MovieReviewResponse
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string CreatorName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string ReviewText { get; set; } = string.Empty;
        public DateTime PublishedAtUtc { get; set; }
    }
}