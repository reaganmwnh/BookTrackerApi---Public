using BookTracker.Data;
using BookTracker.Models.DbModels;

namespace BookTracker.Tests.Helpers
{
    public static class TestData
    {
        public const int UserOneId = 1;
        public const int UserTwoId = 2;
        public const int UserThreeId = 3;
        public const int UserOneReviewId = 3;
        public const int UserTwoReviewId = 4;
        public const int BookId = 6;
        public const string BookIsbn = "9780306406157";
        public const int TagIdOne = 1;
        public const int TagIdTwo = 2;
        public const int TagIdThree = 3;


        public static void SeedUsersAndReviews(AppDbContext context)
        {
            context.AppUsers.Add(new AppUser { AppUserId = UserOneId, Username = "toadstool", IdentityId = "identity-1" });
            context.AppUsers.Add(new AppUser { AppUserId = UserTwoId, Username = "bullfrog", IdentityId = "identity-2" });
            context.AppUsers.Add(new AppUser { AppUserId = UserThreeId, Username = "dewdrop", IdentityId = "identity-3" });
            context.Books.Add(new Book { BookId = BookId, Title = "Title", Isbn = BookIsbn });
            context.Reviews.Add(new Review { AppUserId = UserOneId, ReviewId = UserOneReviewId, BookId = BookId, Rating = 1, Notes = "abc" });
            context.Reviews.Add(new Review { AppUserId = UserTwoId, ReviewId = UserTwoReviewId, BookId = BookId });
            context.Tags.Add(new Tag { TagId = TagIdOne, Name = "fantasy" });
            context.Tags.Add(new Tag { TagId = TagIdTwo, Name = "horror" });
            context.Tags.Add(new Tag { TagId = TagIdThree, Name = "characters" });
            context.ReviewTags.Add(new ReviewTag { ReviewId = UserOneReviewId, TagId = 1, LikeFlag = true });
            context.ReviewTags.Add(new ReviewTag { ReviewId = UserTwoReviewId, TagId = TagIdOne, LikeFlag = true });
            context.ReviewTags.Add(new ReviewTag { ReviewId = UserTwoReviewId, TagId = TagIdTwo, LikeFlag = true });
            context.ReviewTags.Add(new ReviewTag { ReviewId = UserTwoReviewId, TagId = TagIdThree, LikeFlag = false });
            context.Settings.Add(new Settings { AppUserId = UserTwoId, Rating = false, Notes = false });
            context.SaveChanges();

        }

    }
}
