using System.ComponentModel.DataAnnotations;

namespace MoviesAdministration.ViewModels
{
    public class ReviewFormViewModel
    {
        public int MovieId { get; set; }

        [Range(0, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(1000)]
        public string ReviewText { get; set; } = string.Empty;
    }
}

