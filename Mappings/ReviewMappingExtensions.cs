using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;
using BookTracker.Models.DbModels;

namespace BookTracker.Mappings
{
    public static class ReviewMappingExtensions
    {

        public static ReviewResponse ToResponse(this Review review)
        {
            ArgumentNullException.ThrowIfNull(review);

            return new ReviewResponse
            {
                ReviewId = review.ReviewId,
                BookId = review.BookId,
                Rating = review.Rating,
                Notes = review.Notes,
                LikeTags = LikedTagNames(review.ReviewTags),
                DislikeTags = DislikedTagNames(review.ReviewTags),
                Mood = review.Mood,
                Speed = review.Speed,
                Ownership = review.Ownership,
                Cost = review.Cost,
                StartDate = review.StartDate,
                EndDate = review.EndDate,
                ReadingDaysCount = ReadingDays(review.StartDate, review.EndDate),
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt,
                Status = review.Status,
                IsPublic = review.IsPublic
            };

        }

        public static ReviewDetailedResponse ToDetailedResponse(this Review review)
        {
            ArgumentNullException.ThrowIfNull(review);
            return new ReviewDetailedResponse
            {
                ReviewId = review.ReviewId,
                AppUserId = review.AppUserId,
                Username = review.AppUser.Username,
                BookId = review.BookId,
                Book = review.Book?.ToResponse(),
                Rating = review.Rating,
                Notes = review.Notes,
                LikeTags = LikedTagNames(review.ReviewTags),
                DislikeTags = DislikedTagNames(review.ReviewTags),
                Mood = review.Mood,
                Speed = review.Speed,
                Ownership = review.Ownership,
                Cost = review.Cost,
                Status = review.Status,
                StartDate = review.StartDate,
                EndDate = review.EndDate,
                ReadingDaysCount = ReadingDays(review.StartDate, review.EndDate),
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt,
                IsPublic = review.IsPublic
            };
        }

        public static Review ToEntity(this CreateReviewRequest request, int userId)
        {
            ArgumentNullException.ThrowIfNull(request);
            return new Review
            {
                AppUserId = userId,
                BookId = request.BookId,
                Rating = request.Rating,
                Notes = request.Notes,
                Mood = request.Mood,
                Speed = request.Speed,
                Ownership = request.Ownership,
                Cost = request.Cost,
                Status = request.Status,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                IsPublic = request.IsPublic
            };
        }

        public static void UpdateFrom(this Review review, UpdateReviewRequest request)
        {
            ArgumentNullException.ThrowIfNull(review);
            ArgumentNullException.ThrowIfNull(request);
            review.BookId = request.BookId;
            review.Rating = request.Rating;
            review.Notes = request.Notes;
            review.Mood = request.Mood;
            review.Speed = request.Speed;
            review.Ownership = request.Ownership;
            review.Cost = request.Cost;
            review.Status = request.Status;
            review.StartDate = request.StartDate;
            review.EndDate = request.EndDate;
            review.UpdatedAt = DateTime.UtcNow;
            review.IsPublic = request.IsPublic;
        }

        private static int? ReadingDays(DateTime? start, DateTime? end)
        {
            if(start == null || end == null) return null;
            if (end < start) return null;

            var startDate = start.Value;
            var endDate = end.Value;

           return DateOnly.FromDateTime(endDate).DayNumber - DateOnly.FromDateTime(startDate).DayNumber + 1;

        }

        private static List<string> LikedTagNames(ICollection<ReviewTag> tags)
        {
            return tags?.Where(rt => rt.LikeFlag).Select(rt => rt.Tag.Name).ToList() ?? new List<string>();
        }

        private static List<string>DislikedTagNames(ICollection<ReviewTag> tags)
        {
            return tags?.Where(rt => !rt.LikeFlag).Select(rt => rt.Tag.Name).ToList() ?? new List<string>();
        }
    }
}
