namespace BookTracker.DTOs.Responses
{
    public class ReviewDetailedResponse
    {
        public int ReviewId { get; set; }

        public int AppUserId { get; set; }

        public required string Username { get; set; }

        public int BookId { get; set; }

        public BookResponse? Book { get; set; }

        public int? Rating { get; set; }

        public string? Notes { get; set; }

        public List<string> LikeTags { get; set; } = new List<string>();

        public List<string> DislikeTags { get; set; } = new List<string>();

        public int? Mood { get; set; }

        public int? Speed { get; set; }

        public byte? Ownership { get; set; }

        public decimal? Cost { get; set; }
        public int? Status { get; set; }
        public bool IsPublic { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int? ReadingDaysCount { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
