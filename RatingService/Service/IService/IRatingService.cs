using RatingService.Dto;
using RatingService.Model;

namespace RatingService.Service.IService
{
    public interface IRatingService
    {
        Task<IEnumerable<Rating>> GetAllRatingsAsync();
        Task<Rating?> GetRatingByIdAsync(int id);
        Task<IEnumerable<Rating>> GetRatingsByMovieIdAsync(int movieId);
        Task<IEnumerable<Rating>> GetRatingsByUserIdAsync(int userId);
        Task<Rating?> GetUserRatingForMovieAsync(int userId, int movieId);
        Task<Rating> CreateRatingAsync(Rating rating);
        Task<Rating?> UpdateRatingAsync(int id, Rating rating);
        Task<bool> DeleteRatingAsync(int id);
        Task<MovieRatingStats> GetMovieRatingStatsAsync(int movieId);
        Task<IEnumerable<MovieRatingStats>> GetTopRatedMoviesAsync(int limit = 10);
    }
}
