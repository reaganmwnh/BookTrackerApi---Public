using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;
using System.Net;
using System.Net.Http.Json;

namespace BookTracker.Tests.Integration
{
    public class ReviewIntegrationTests(ApiFactory factory) : IClassFixture<ApiFactory>
    {
        [Fact]
        public async Task GetAllReviews_TwoUsers_WrongIdAccessReturn404()
        {
            using var userA = await AuthHelper.CreateLoggedInClientAsync(factory);
            using var userB = await AuthHelper.CreateLoggedInClientAsync(factory);

            var request = new CreateReviewRequest
            {
                BookId = 6,
                Rating = 1
            };

            var response = await userA.PostAsJsonAsync("/api/reviews/create-review", request);
            var created = await response.Content.ReadFromJsonAsync<ReviewResponse>();

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var reviewId = created.ReviewId;
            var getResponse = await userB.GetAsync($"/api/reviews/get-review-by-id/{reviewId}");

            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

            var updateRequest = new UpdateReviewRequest
            {
                BookId = 6,
                Rating = 2
            };
            var putResponse = await userB.PutAsJsonAsync($"/api/reviews/update-review/{reviewId}", updateRequest);

            Assert.Equal(HttpStatusCode.NotFound, putResponse.StatusCode);


            var deleteResponse = await userB.DeleteAsync($"/api/reviews/delete-review/{reviewId}");
            Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);

            var correctUserGet = await userA.GetAsync($"/api/reviews/get-review-by-id/{reviewId}");
            Assert.Equal(HttpStatusCode.OK, correctUserGet.StatusCode);
            var review = await correctUserGet.Content.ReadFromJsonAsync<ReviewResponse>();
            Assert.Equal(1, review.Rating);

        }

        [Fact]
        public async Task GetReviews_PaginationNumberClamped()
        {
            using var client = await AuthHelper.CreateLoggedInClientAsync(factory);

            var response = await client.GetAsync("/api/reviews/get-all-reviews?page=1&pageSize=1000");
            var result = await response.Content.ReadFromJsonAsync<PagedResponse<ReviewResponse>>();

            Assert.NotNull(response);
            Assert.Equal(100, result.PageSize);

        }

        [Theory]
        [MemberData(nameof(BadInput))]
        public async Task CreateReview_BadInput_Returns400(CreateReviewRequest request)
        {
            using var client = await AuthHelper.CreateLoggedInClientAsync(factory);
            var response = await client.PostAsJsonAsync("/api/reviews/create-review", request);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        public static TheoryData<CreateReviewRequest> BadInput => new()
        {
            {new CreateReviewRequest{ BookId = 6, Rating = 6 } },
            {new CreateReviewRequest{ BookId = 0, Rating = 3 } },
            {new CreateReviewRequest{ BookId = 6, Speed = 4 } }
        };
    }
}
