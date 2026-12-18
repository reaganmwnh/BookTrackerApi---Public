
namespace BookTracker.Models.DbModels
{
    public class Review
    {
        public int ReviewId { get; set; }

        public int AppUserId { get; set; }

        public required int BookId { get; set; }

        public int? Rating { get; set; }

        public string? Notes { get; set; }

        public int? Mood { get; set; }

        public int? Speed { get; set; }

        public byte? Ownership { get; set; }

        public decimal? Cost { get; set; }

        public int? Status { get; set; }
        public bool IsPublic { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ReviewTag> ReviewTags { get; set; } = new List<ReviewTag>();
        public AppUser AppUser { get; set; } = null!;
        public Book Book { get; set; } = null!;
    }
}
