using System;
using System.ComponentModel.DataAnnotations;

namespace MoviesAdministration.Models
{
    public class MovieReview
    {
        public int Id { get; set; }

        public int MovieId { get; set; }

        public Movie? Movie { get; set; }

        [Required]
        public string CriticId { get; set; } = string.Empty;

        [Range(0, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(1000)]
        public string ReviewText { get; set; } = string.Empty;

        public bool IsPublished { get; set; } = false;

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? PublishedAtUtc { get; set; }
    }
}