namespace MovieAPI.DTOs
{
    public class MovieDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int Duration { get; set; }

        // DTOs/MovieDto.cs - sammanfattad vy
        // public record MovieDto(int Id, string Title, int Year, int Duration, string Genre);
    }
}
