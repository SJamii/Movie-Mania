using Microsoft.EntityFrameworkCore;
using MovieService.Data;
using RatingService.Dto;
using RatingService.Model;
using RatingService.Service.IService;

namespace RatingService.Service
{
    public class RatingServiceImpl : IRatingService
    {
        private readonly AppDbContext _context;

        public RatingServiceImpl(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Rating>> GetAllRatingsAsync()
        {
            return await _context.Ratings.OrderByDescending(r => r.CreatedAt).ToListAsync();
        }

        public async Task<Rating?> GetRatingByIdAsync(int id)
        {
            return await _context.Ratings.FindAsync(id);
        }

        public async Task<IEnumerable<Rating>> GetRatingsByMovieIdAsync(int movieId)
        {
            return await _context.Ratings
                .Where(r => r.MovieId == movieId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Rating>> GetRatingsByUserIdAsync(int userId)
        {
            return await _context.Ratings
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Rating?> GetUserRatingForMovieAsync(int userId, int movieId)
        {
            return await _context.Ratings
                .FirstOrDefaultAsync(r => r.UserId == userId && r.MovieId == movieId);
        }

        public async Task<Rating> CreateRatingAsync(Rating rating)
        {
            // Check if user already rated this movie
            var existingRating = await GetUserRatingForMovieAsync(rating.UserId, rating.MovieId);
            if (existingRating != null)
            {
                // Update existing rating
                existingRating.Score = rating.Score;
                existingRating.Review = rating.Review;
                existingRating.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return existingRating;
            }

            _context.Ratings.Add(rating);
            await _context.SaveChangesAsync();
            return rating;
        }

        public async Task<Rating?> UpdateRatingAsync(int id, Rating rating)
        {
            var existingRating = await _context.Ratings.FindAsync(id);
            if (existingRating == null) return null;

            existingRating.Score = rating.Score;
            existingRating.Review = rating.Review;
            existingRating.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existingRating;
        }

        public async Task<bool> DeleteRatingAsync(int id)
        {
            var rating = await _context.Ratings.FindAsync(id);
            if (rating == null) return false;

            _context.Ratings.Remove(rating);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<MovieRatingStats> GetMovieRatingStatsAsync(int movieId)
        {
            var ratings = await _context.Ratings
                .Where(r => r.MovieId == movieId)
                .ToListAsync();

            if (!ratings.Any())
            {
                return new MovieRatingStats
                {
                    MovieId = movieId,
                    AverageRating = 0,
                    TotalRatings = 0,
                    RatingDistribution = new Dictionary<int, int>()
                };
            }

            var averageRating = ratings.Average(r => r.Score);
            var distribution = ratings
                .GroupBy(r => r.Score)
                .ToDictionary(g => g.Key, g => g.Count());

            return new MovieRatingStats
            {
                MovieId = movieId,
                AverageRating = Math.Round(averageRating, 2),
                TotalRatings = ratings.Count,
                RatingDistribution = distribution
            };
        }

        public async Task<IEnumerable<MovieRatingStats>> GetTopRatedMoviesAsync(int limit = 10)
        {
            var movieRatings = await _context.Ratings
                .GroupBy(r => r.MovieId)
                .Select(g => new MovieRatingStats
                {
                    MovieId = g.Key,
                    AverageRating = Math.Round(g.Average(r => r.Score), 2),
                    TotalRatings = g.Count()
                })
                .Where(s => s.TotalRatings >= 3) // Minimum 3 ratings to be considered
                .OrderByDescending(s => s.AverageRating)
                .ThenByDescending(s => s.TotalRatings)
                .Take(limit)
                .ToListAsync();

            return movieRatings;
        }
    }
}
