using BookTracker.DTOs.Responses;

namespace BookTracker.Services.Internal
{
    public interface IBookService
    {
        Task<PagedResponse<BookResponse>> GetAllBooksAsync(int page, int pageSize);
        Task<List<BookWithUserReviewResponse>> GetBookshelfAsync();
        Task<BookResponse> GetBookByIdAsync(int id);
        Task<BookResponse> GetBookByIsbnAsync(string isbn);

        Task<(BookResponse book, bool created)> ImportBookFromIsbnAsync(string isbn, CancellationToken cancellationToken);
        Task<List<BookResponse>> SearchIsbnAsync(string searchTerm, int page, int pageSize, CancellationToken cancellationToken);
    }
}
