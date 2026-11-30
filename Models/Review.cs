using System.ComponentModel.DataAnnotations;

namespace MovieAPI.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string ReviewerName { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Ranking måste vara mellan 1 och 5.")]
        public int Rating { get; set; }

        public int MovieId { get; set; }
        public Movie Movie { get; set; } = null!;   // Navigation property
    }
}
