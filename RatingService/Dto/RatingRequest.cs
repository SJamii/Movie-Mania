namespace RatingService.Dto
{
    public class RatingRequest
    {
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public int Score { get; set; }
        public string Review { get; set; } = string.Empty;
    }
}
