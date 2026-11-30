namespace MovieAPI.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Duration { get; set; }   // Minuter

        // Främmande nyckel till Genre
        public int GenreId { get; set; }    // FK
        public Genre Genre { get; set; } = null!;   // Navigation property

        public MovieDetails? Details { get; set; }

        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Actor> Actors { get; set; } = new List<Actor>();
    }
}


