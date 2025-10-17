namespace RatingService.Dto
{
    public class MovieRatingStats
    {
        public int MovieId { get; set; }
        public double AverageRating { get; set; }
        public int TotalRatings { get; set; }
        public Dictionary<int, int> RatingDistribution { get; set; } = new();
    }
}
