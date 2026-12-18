
namespace BookTracker.DTOs.Responses
{
    public class BookWithUserReviewResponse
    {
        public required int BookId { get; set; }
        public required string Isbn { get; set; }

        public string? Title { get; set; }

        public string? Author { get; set; }

        public string? Description { get; set; }

        public string? CoverImageUrl { get; set; }

        public DateOnly? PublishDate { get; set; }

        public int? PageSize { get; set; }

        public string? Publisher { get; set; }

        public List<ReviewResponse> Reviews { get; set; } = new List<ReviewResponse>();
    }
}
