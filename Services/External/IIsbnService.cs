using BookTracker.DTOs.Responses;

namespace BookTracker.Services.External
{
    public interface IIsbnService
    {
        Task<IsbnApiBookDto?> GetBookByIsbnAsync(string isbn, CancellationToken cancellationToken = default);
        Task<List<IsbnApiBookDto>> SearchBooksAsync(string query, int page, int pageSize, CancellationToken cancellationToken = default);
    }
}
