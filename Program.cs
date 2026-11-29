
using Microsoft.EntityFrameworkCore;
using MovieAPI.Data;

namespace MovieAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Mannuell registrering av DbContext med connection string
            // AddDbContext<T> registrerar DbContext som en service i DI-containern, vilket gör det möjligt att injicera den i andra delar av applikationen.
            // AddDbContext<T> gör contexten scoped automatiskt, vilket innebär att en ny instans av contexten skapas för varje HTTP-förfrågan.
            // Detta är viktigt för att undvika problem med delad state mellan olika förfrågningar.
            builder.Services.AddDbContext<MovieApiContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("MovieApiContext")));

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
