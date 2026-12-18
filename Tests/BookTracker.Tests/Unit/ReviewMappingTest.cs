using BookTracker.Models.DbModels;
using BookTracker.Mappings;


namespace BookTracker.Tests.Unit
{
    public class ReviewMappingTest
    {
        [Theory]
        [MemberData(nameof(ReadingDays))]
        public void ToResponse_ReadingDates_ComputesReadingDaysCount(DateTime? start, DateTime? end, int? expected)
        {
            var review = new Review { BookId = 1, StartDate = start, EndDate = end };
            var response = review.ToResponse();
            Assert.Equal(expected, response.ReadingDaysCount);
        }


        public static TheoryData<DateTime?, DateTime?, int?> ReadingDays => new()
        {
            {new DateTime(2026, 6, 19), new DateTime(2026, 6, 20), 2 },
            {new DateTime(2026, 6, 19), new DateTime(2026, 6, 19), 1 },
            {new DateTime(2028, 2, 28), new DateTime(2028, 3, 1), 3 },
            {new DateTime(2028, 2, 28), new DateTime(2028, 1, 1), null },
            {null, new DateTime(2028, 1, 1), null },
            {new DateTime(2028, 1, 1), null, null },
            {null, null, null },
            {new DateTime(2026, 6, 19, 23, 59, 30), new DateTime(2026, 6, 20, 0, 0, 1), 2 },
            {new DateTime(2026, 6, 30), new DateTime(2026, 7, 1), 2 },
            {new DateTime(2026, 12, 31), new DateTime(2027, 1, 1), 2 },
        };

        [Fact]
        public void ToResponse_TagList_LikesAndDislikes()
        {
            var review = new Review
            {
                BookId = 1,
                ReviewTags = new List<ReviewTag> {
                    new ReviewTag{ Tag = new Tag { Name = "liked" }, LikeFlag = true},
                    new ReviewTag{ Tag = new Tag { Name = "disliked" }, LikeFlag = false }
                }
            };

            var response = review.ToResponse();
            Assert.Equal(["liked"], response.LikeTags);
            Assert.Equal(["disliked"], response.DislikeTags);
        }

        [Fact]
        public void ToReponse_NoTags_ReturnsEmptyList()
        {
            var review = new Review { BookId = 1 };
            var response = review.ToResponse();
            Assert.Empty(response.LikeTags);
            Assert.Empty(response.DislikeTags);
        }

    }
}
