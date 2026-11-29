using Microsoft.EntityFrameworkCore;
using MovieAPI.Models;

namespace MovieAPI.Data
{
    public class MovieApiContext : DbContext
    {
        // Konstruktorn tar emot inställningarna (databas, anslutningssträng)
        // från AddDbContext och skickar dem vidare till basklassen.
        public MovieApiContext(DbContextOptions<MovieApiContext> options)
            : base(options)
        {
        }

        // Varje DbSet representerar en tabell i databasen. 
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();
    }
}
