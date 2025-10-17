using Microsoft.EntityFrameworkCore;
using MovieService.Model;

namespace MovieService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Transformers",
                    Genre = "Action",
                    Year = 2015,
                    Director = "Director A",
                    Description = "Descrition for transformers"
                },
                new Movie
                {
                    Id = 2,
                    Title = "Avengers",
                    Genre = "Drama",
                    Year = 2020,
                    Director = "Director B",
                    Description = "Description for avengers"
                },
                new Movie
                {
                    Id = 3,
                    Title = "Fifty shades of grey",
                    Genre = "Romance",
                    Year = 2024,
                    Director = "Director C",
                    Description = "Description for fifty shades of grey"
                },
                new Movie
                {
                    Id = 4,
                    Title = "No Mercy",
                    Genre = "Horror",
                    Year = 2022,
                    Director = "Director D",
                    Description = "Description for no mercy"
                },
                new Movie
                {
                    Id = 5,
                    Title = "Life is beautiful",
                    Genre = "Family",
                    Year = 2021,
                    Director = "Director E",
                    Description = "Description for life if beautiful"
                }
            );
        }
    }
}
