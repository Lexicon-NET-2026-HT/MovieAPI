using System.ComponentModel.DataAnnotations.Schema;

namespace MovieAPI.Models
{
    public class MovieDetails
    {
        public int Id { get; set; }
        public String Synopsis { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Budget { get; set; }
        // Främmande nyckel till Movie
        public int MovieId { get; set; }
        public Movie Movie { get; set; } = null!;   // Navigation property
    }
}

