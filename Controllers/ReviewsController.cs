
using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;
using BookTracker.Services.Internal;
using Microsoft.AspNetCore.Mvc;

namespace BookTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        /// <summary>
        /// Returns list of all reviews of the current user
        /// </summary>
        /// <param name="page">current page number</param>
        /// <param name="pageSize">number of items per page</param>
        [HttpGet("get-all-reviews")]
        public async Task<ActionResult<PagedResponse<ReviewResponse>>> GetAllReviews(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            return await _reviewService.GetAllReviewsAsync(page, pageSize);
        }

        /// <summary>
        /// Returns detailed review for user by review id
        /// </summary>
        /// <param name="id">Review Id</param>
        [HttpGet("get-review-by-id/{id}")]
        public async Task<ActionResult<ReviewDetailedResponse>> GetReviewById(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);
            return review;
        }

        /// <summary>
        /// Creates a review for the current user
        /// </summary>
        /// <param name="request">Create Review request</param>
        [HttpPost("create-review")]
        public async Task<ActionResult<ReviewResponse>> CreateReview(CreateReviewRequest request)
        {
            var response = await _reviewService.CreateReviewAsync(request);
            return CreatedAtAction(
                nameof(GetReviewById),
                routeValues: new { id = response.ReviewId },
                value: response
            );
        }

        /// <summary>
        /// Update the matching review for the current user
        /// </summary>
        /// <param name="id">Review Id</param>
        /// <param name="request">Update request</param>
        /// <returns>404 if review not found</returns>
        [HttpPut("update-review/{id}")]
        public async Task<ActionResult<ReviewResponse>> UpdateReview(int id, UpdateReviewRequest request)
        {
            var response = await _reviewService.UpdateReviewAsync(id, request);
            return response;
        }

        /// <summary>
        /// Deletes review for current user
        /// </summary>
        /// <param name="id">Review Id</param>
        /// <returns>404 if review not found</returns>
        [HttpDelete("delete-review/{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            await _reviewService.DeleteReviewAsync(id);
            return NoContent();

        }
    }
}
