
using BookTracker.Data;
using BookTracker.DTOs.Requests;
using BookTracker.Exceptions;
using BookTracker.Services.Internal;
using BookTracker.Tests.Fakes;
using BookTracker.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Tests.Services
{
    public class ReviewServiceTests : IDisposable
    {
        private readonly TestDatabase _db = new();
        private readonly FakeCurrentUserService _user = new();

        //Get Tests
        [Fact]
        public async Task GetAllReviewsAsync_TwoUsers_ReturnsOnlyCurrentUsers()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);

            var reviews = await service.GetAllReviewsAsync(1, 10);

            var review = Assert.Single(reviews.Items);
            Assert.Equal(TestData.UserOneReviewId, review.ReviewId);
        }

        [Fact]
        public async Task GetAllReviewsAsync_UserWithNoReviews_ReturnsEmpty()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserThreeId;
            var service = CreateService(context);

            var reviews = await service.GetAllReviewsAsync(1, 10);
            Assert.Empty(reviews.Items);
        }

        [Fact]
        public async Task GetReviewByIdAsync_OtherUserReview_ThrowsNotFound()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);

            await Assert.ThrowsAsync<ReviewNotFoundException>(() => service.GetReviewByIdAsync(TestData.UserTwoReviewId));
        }

        [Fact]
        public async Task GetReviewByIdAsync_OwnReview_ReturnsReview()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);

            var review = await service.GetReviewByIdAsync(TestData.UserOneReviewId);
            Assert.NotNull(review);

            Assert.Equal(TestData.UserOneReviewId, review.ReviewId);
            Assert.Equal("toadstool", review.Username);
            Assert.Equal(TestData.BookId, review.Book.BookId);
        }

        [Fact]
        public async Task GetReviewByIdAsync_NotFound_ThrowsNotFound()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);

            await Assert.ThrowsAsync<ReviewNotFoundException>(() => service.GetReviewByIdAsync(999));
        }

        [Fact]
        public async Task GetAllReviewsAsync_VerifyResponseShape()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserTwoId;
            var service = CreateService(context);

            var result = await service.GetAllReviewsAsync(0, 10);

            var review = result.Items.Find(r => r.ReviewId == TestData.UserTwoReviewId);
            Assert.NotNull(review);
            Assert.Equal(["fantasy", "horror"], review.LikeTags);
            Assert.Equal(["characters"], review.DislikeTags);
        }

        [Fact]
        public async Task GetReviews_ReturnsNewestReviewFirst()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);

            var request1 = new CreateReviewRequest
            {
                BookId = 6,
                Rating = 2
            };

            var result1 = await service.CreateReviewAsync(request1);
            Assert.NotNull(result1);

            var result2 = await service.GetAllReviewsAsync(1, 10); ;
            Assert.NotNull(result2);

            Assert.Equal(result1.ReviewId, result2.Items[0].ReviewId);
            Assert.Equal(2, result2.TotalCount);
        }

        //Create Tests

        [Fact]
        public async Task CreateReview_BookDoesNotExist_ThrowsBookNotFoundException()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);
            var request = new CreateReviewRequest
            {
                BookId = 999,
            };

            await Assert.ThrowsAsync<BookNotFoundException>(() => service.CreateReviewAsync(request));
        }


        [Theory]
        [MemberData(nameof(TagsOnReview))]
        public async Task CreateReviewAsync_NewAndExistingTags_ReusesExisting(List<string> likeTags, List<string> dislikeTags, List<string> expected)
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);
            var request = new CreateReviewRequest
            {
                BookId = TestData.BookId,
                LikeTags = likeTags,
                DislikeTags = dislikeTags,
            };

            await service.CreateReviewAsync(request);

            using var check = _db.CreateContext();
            var names = await check.Tags.Select(t => t.Name).ToListAsync();
            Assert.Equivalent(expected, names);
        }

        public static TheoryData<List<string>, List<string>, List<string>> TagsOnReview => new()
        {
            {["fantasy", "horror"], ["adventure", "characters"], ["fantasy", "horror", "adventure", "characters"] },
            {["fantasy", "horror"], ["horror", "characters"], ["fantasy", "horror", "characters"] }
        };

        [Theory, MemberData(nameof(ReviewTagFlags))]
        public async Task CreateReviewAsync_WithTags_LinksWithFlags(List<string> likeTags, List<string> dislikeTags, Dictionary<string, bool> expected)
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);
            var request = new CreateReviewRequest
            {
                BookId = TestData.BookId,
                LikeTags = likeTags,
                DislikeTags = dislikeTags,
            };

            var result = await service.CreateReviewAsync(request);
            Assert.NotNull(result);

            var reviewTags = await GetTagFlagsAsync(result.ReviewId);
            Assert.Equivalent(expected, reviewTags);
        }

        public static TheoryData<List<string>, List<string>, Dictionary<string, bool>> ReviewTagFlags => new()
        {
            {["fantasy", "horror"], ["horror", "characters"],
                new Dictionary<string, bool>
                {
                    ["fantasy"] =  true,
                    ["horror"] = true,
                    ["characters"] = false
                }
            },
            {["adventure", "characters"], ["pacing", "theme"],
                new Dictionary<string, bool>
                {
                    ["adventure"] =  true,
                    ["characters"] = true,
                    ["pacing"] = false,
                    ["theme"] = false
                }
            }
        };

        [Fact]
        public async Task CreateReview_OwnReview_GetsIdFromLogin()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserTwoId;
            var service = CreateService(context);

            var review = new CreateReviewRequest
            {
                BookId = TestData.BookId,
            };
            var result = await service.CreateReviewAsync(review);
            Assert.NotNull(result);

            using var check = _db.CreateContext();
            var checkResult = await check.Reviews.SingleAsync(r => r.ReviewId == result.ReviewId);
            Assert.Equal(2, checkResult.AppUserId);
        }

        //Update Tests

        [Fact]
        public async Task UpdateReview_BookDoesNotExist_ThrowsBookNotFoundException()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);
            var request = new UpdateReviewRequest
            {
                BookId = 999,
            };

            await Assert.ThrowsAsync<BookNotFoundException>(() => service.UpdateReviewAsync(3, request));
        }

        [Fact]
        public async Task UpdateReviewAsync_NotFound_ThrowsNotFound()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);
            var request = new UpdateReviewRequest
            {
                BookId = TestData.BookId
            };

            await Assert.ThrowsAsync<ReviewNotFoundException>(() => service.UpdateReviewAsync(999, request));
        }

        [Fact]
        public async Task UpdateReview_RemoveTagFromOwn_OtherReviewsUnaffected_ThrowsNotFound()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserTwoId;
            var service = CreateService(context);
            var request = new UpdateReviewRequest
            {
                BookId = TestData.BookId,
                LikeTags = new List<string>(),
                DislikeTags = new List<string>(),
            };

            await Assert.ThrowsAsync<ReviewNotFoundException>(() => service.UpdateReviewAsync(TestData.UserOneReviewId, request));

            using var check = _db.CreateContext();
            var reviewTagsCount = await check.ReviewTags.CountAsync(r => r.ReviewId == TestData.UserOneReviewId);
            Assert.Equal(1, reviewTagsCount);
        }

        [Fact]
        public async Task UpdateReview_OwnReview_FieldsUpdate()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);
            var request = new UpdateReviewRequest
            {
                BookId = TestData.BookId,
                Rating = 4,
                Notes = "123"
            };

            var result = await service.UpdateReviewAsync(TestData.UserOneReviewId, request);
            Assert.NotNull(result);

            using var check = _db.CreateContext();
            var reviewCheck = await check.Reviews.SingleOrDefaultAsync(r => r.ReviewId == TestData.UserOneReviewId);
            Assert.Equal("123", reviewCheck.Notes);
            Assert.Equal(4, reviewCheck.Rating);
        }

        [Theory, MemberData(nameof(ReviewTagFlags))]
        public async Task UpdateReviewAsync_UntaggedReview_AddsTags(List<string> likeTags, List<string> dislikeTags, Dictionary<string, bool> expected)
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);
            var request = new UpdateReviewRequest
            {
                BookId = TestData.BookId,
                LikeTags = likeTags,
                DislikeTags = dislikeTags,
            };

            var result = await service.UpdateReviewAsync(TestData.UserOneReviewId, request);
            Assert.NotNull(result);

            var reviewTags = await GetTagFlagsAsync(TestData.UserOneReviewId);
            Assert.Equal(expected, reviewTags);
        }

        [Theory, MemberData(nameof(UpdateTagFlags))]
        public async Task UpdateReviewAsync_TaggedReview_ReplacesLinksKeepsTags(List<string> likeTags, List<string> dislikeTags, Dictionary<string, bool> expected, int expectedTagCount)
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserTwoId;
            var service = CreateService(context);
            var request = new UpdateReviewRequest
            {
                BookId = TestData.BookId,
                LikeTags = likeTags,
                DislikeTags = dislikeTags,
            };

            var result = await service.UpdateReviewAsync(TestData.UserTwoReviewId, request);
            Assert.NotNull(result);

            var reviewTags = await GetTagFlagsAsync(TestData.UserTwoReviewId);
            Assert.Equivalent(expected, reviewTags);

            using var check = _db.CreateContext();
            var tagsCount = await check.Tags.CountAsync();
            Assert.Equal(expectedTagCount, tagsCount);
        }

        public static TheoryData<List<string>, List<string>, Dictionary<string, bool>, int> UpdateTagFlags => new()
        {
            {["fantasy", "horror"], ["horror", "characters"],
                new Dictionary<string, bool>
                {
                    ["fantasy"] =  true,
                    ["horror"] = true,
                    ["characters"] = false
                }, 3
            },
            {[" Fantasy ", "horror"], ["horror", "characters"],
                new Dictionary<string, bool>
                {
                    ["fantasy"] =  true,
                    ["horror"] = true,
                    ["characters"] = false
                }, 3
            },
            {["characters"], ["fantasy", "horror"],
                new Dictionary<string, bool>
                {
                    ["fantasy"] =  false,
                    ["horror"] = false,
                    ["characters"] = true,
                }, 3
            },
            {["fantasy"], [],
                new Dictionary<string, bool>
                {
                    ["fantasy"] =  true,
                }, 3
            },
            {["fantasy", "pacing"], ["horror", "theming", "romance"],
                new Dictionary<string, bool>
                {
                    ["fantasy"] =  true,
                    ["pacing"] =  true,
                    ["horror"] =  false,
                    ["theming"] =  false,
                    ["romance"] =  false,
                }, 6
            }
        };

        [Fact]
        public async Task UpdateReviewAsync_OtherUsersReview_ThrowsNotFound()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);
            UpdateReviewRequest request = new UpdateReviewRequest
            {
                BookId = TestData.BookId,
                LikeTags = new List<string>(),
                DislikeTags = new List<string>()
            };

            await Assert.ThrowsAsync<ReviewNotFoundException>(() => service.UpdateReviewAsync(TestData.UserTwoReviewId, request));;

            //check that update was unable to modify review tags
            using var check = _db.CreateContext();
            var reviewTagsCount = await check.ReviewTags.CountAsync(rt => rt.ReviewId == TestData.UserTwoReviewId);
            Assert.Equal(3, reviewTagsCount);

        }

        //Delete Tests

        [Fact]
        public async Task DeleteReviewAsync_ThrowsNotFound()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);

            await Assert.ThrowsAsync<ReviewNotFoundException>(() => service.DeleteReviewAsync(999));
        }

        [Fact]
        public async Task DeleteReviewAsync_OtherUsersReview_ThrowsNotFound()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserOneId;
            var service = CreateService(context);

            await Assert.ThrowsAsync<ReviewNotFoundException>(() => service.DeleteReviewAsync(TestData.UserTwoReviewId));

            using var check = _db.CreateContext();
            var resultCheck = await check.Reviews.SingleOrDefaultAsync(r => r.ReviewId == TestData.UserTwoReviewId);
            Assert.NotNull(resultCheck);

        }

        [Fact]
        public async Task DeleteReviewAsync_OwnReview_DeletesReviewAndLinks()
        {
            using var context = _db.CreateContext();
            TestData.SeedUsersAndReviews(context);
            _user.UserId = TestData.UserTwoId;
            var service = CreateService(context);

            await service.DeleteReviewAsync(TestData.UserTwoReviewId);

            using var check = _db.CreateContext();
            var resultCheck = await check.Reviews.SingleOrDefaultAsync(r => r.ReviewId == TestData.UserTwoReviewId);
            Assert.Null(resultCheck);

            var reviewTagsCount = await check.ReviewTags.CountAsync(rt => rt.ReviewId == TestData.UserTwoReviewId);
            Assert.Equal(0, reviewTagsCount);

        }



        /// <summary>
        /// Seeds db with two users (1 & 2), one book, 2 reviews, and 3 tags with 3 linked all on review 4 and 1 on review 3 
        /// </summary>

        private ReviewService CreateService(AppDbContext context)
        {
            return new ReviewService(context, _user, new TagService(context));
        }

        public void Dispose() => _db.Dispose();

        private async Task<Dictionary<string, bool>> GetTagFlagsAsync(int reviewId)
        {
            using var check = _db.CreateContext();
            return await check.ReviewTags.AsNoTracking().Where(rt => rt.ReviewId == reviewId).Select(rt => new { rt.Tag.Name, rt.LikeFlag }).ToDictionaryAsync(x => x.Name, x => x.LikeFlag);
        }

    }
}
