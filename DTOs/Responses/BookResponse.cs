namespace BookTracker.DTOs.Responses
{
    public class BookResponse
    {
        public required int BookId { get; set; }
        public required string Isbn { get; set; }

        public required string Title { get; set; }

        public string? Author { get; set; }

        public string? Description { get; set; }

        public string? CoverImageUrl { get; set; }

        public DateOnly? PublishDate { get; set; }

        public int? PageCount { get; set; }

        public string? Publisher { get; set; }

    }
}
