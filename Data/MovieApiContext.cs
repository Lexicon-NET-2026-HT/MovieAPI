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
        public DbSet<Actor> Actors => Set<Actor>();
        public DbSet<MovieDetails> MovieDetails => Set<MovieDetails>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Konfigurera relationen mellan Movie och Details (en-till-en)
            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Details)
                .WithOne(d => d.Movie)
                .HasForeignKey<MovieDetails>(d => d.MovieId);   // FK ligger på MovieDetails-tabellen

            // Tabellen ska heta MovieActors och ha två kolumner: MovieId och ActorId
            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Actors)
                .WithMany(a => a.Movies)
                .UsingEntity("MovieActors");           
        }
    }
}
