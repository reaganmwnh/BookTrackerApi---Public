
namespace BookTracker.Models.DbModels
{
    public class Book
    {
        public int BookId { get; set; }
    
        public string Isbn { get; set; } = string.Empty;

        public string Title { get; set; } = null!;

        public string? Author { get; set; }

        public string? Description { get; set; }

        public string? CoverImageUrl { get; set; }

        public DateOnly? PublishDate { get; set; } 

        public int? PageCount { get; set; }

        public string? Publisher { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
      
        public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Review> Reviews { get; set; } = new List<Review>();

    }
}

