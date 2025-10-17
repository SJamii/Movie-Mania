using Microsoft.EntityFrameworkCore;
using RatingService.Model;

namespace MovieService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Rating> Ratings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Rating>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Score).IsRequired();
                entity.Property(e => e.Review).HasMaxLength(1000);
                entity.HasIndex(e => new { e.MovieId, e.UserId }).IsUnique();
                entity.HasIndex(e => e.MovieId);
                entity.HasIndex(e => e.UserId);
            });
        }
    }
}
