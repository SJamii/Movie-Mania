using Microsoft.AspNetCore.Mvc;
using RatingService.Dto;
using RatingService.Model;
using RatingService.Service.IService;

namespace RatingService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatingsController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingsController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rating>>> GetRatings()
        {
            var ratings = await _ratingService.GetAllRatingsAsync();
            return Ok(ratings);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Rating>> GetRating(int id)
        {
            var rating = await _ratingService.GetRatingByIdAsync(id);
            if (rating == null) return NotFound();
            return Ok(rating);
        }

        [HttpGet("movie/{movieId}")]
        public async Task<ActionResult<IEnumerable<Rating>>> GetRatingsByMovie(int movieId)
        {
            var ratings = await _ratingService.GetRatingsByMovieIdAsync(movieId);
            return Ok(ratings);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Rating>>> GetRatingsByUser(int userId)
        {
            var ratings = await _ratingService.GetRatingsByUserIdAsync(userId);
            return Ok(ratings);
        }

        [HttpGet("user/{userId}/movie/{movieId}")]
        public async Task<ActionResult<Rating>> GetUserRatingForMovie(int userId, int movieId)
        {
            var rating = await _ratingService.GetUserRatingForMovieAsync(userId, movieId);
            if (rating == null) return NotFound();
            return Ok(rating);
        }

        [HttpPost]
        public async Task<ActionResult<Rating>> CreateRating(RatingRequest request)
        {
            if (request.Score < 1 || request.Score > 5)
                return BadRequest("Rating score must be between 1 and 5");

            var rating = new Rating
            {
                MovieId = request.MovieId,
                UserId = request.UserId,
                Score = request.Score,
                Review = request.Review
            };

            var createdRating = await _ratingService.CreateRatingAsync(rating);
            return CreatedAtAction(nameof(GetRating), new { id = createdRating.Id }, createdRating);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Rating>> UpdateRating(int id, RatingRequest request)
        {
            if (request.Score < 1 || request.Score > 5)
                return BadRequest("Rating score must be between 1 and 5");

            var rating = new Rating
            {
                Score = request.Score,
                Review = request.Review
            };

            var updatedRating = await _ratingService.UpdateRatingAsync(id, rating);
            if (updatedRating == null) return NotFound();
            return Ok(updatedRating);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteRating(int id)
        {
            var deleted = await _ratingService.DeleteRatingAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [HttpGet("movie/{movieId}/stats")]
        public async Task<ActionResult<MovieRatingStats>> GetMovieStats(int movieId)
        {
            var stats = await _ratingService.GetMovieRatingStatsAsync(movieId);
            return Ok(stats);
        }

        [HttpGet("top-rated")]
        public async Task<ActionResult<IEnumerable<MovieRatingStats>>> GetTopRatedMovies([FromQuery] int limit = 10)
        {
            var topRated = await _ratingService.GetTopRatedMoviesAsync(limit);
            return Ok(topRated);
        }
    }
}
