namespace MovieAPI.Models
{
    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation property för att få alla filmer som tillhör denna genre
        // En genre kan ha många filmer, därför ICollection<Movie>
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();

    }
}