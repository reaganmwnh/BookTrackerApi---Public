using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;

namespace BookTracker.Services.Internal
{
    public interface IReviewService
    {
        Task<PagedResponse<ReviewResponse>> GetAllReviewsAsync(int page, int pageSize);
        Task<ReviewDetailedResponse> GetReviewByIdAsync(int reviewId);
        Task<ReviewResponse> CreateReviewAsync(CreateReviewRequest request);
        Task<ReviewResponse> UpdateReviewAsync(int id, UpdateReviewRequest request);
        Task DeleteReviewAsync(int reviewId);
    }
}
