using BookTracker.Data;
using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;
using BookTracker.Exceptions;
using BookTracker.Mappings;
using BookTracker.Models.DbModels;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Services.Internal
{
    public class ReviewService : IReviewService
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly ITagService _tagService;

        public ReviewService(AppDbContext context, ICurrentUserService currentUserService, ITagService tagService)
        {
            _context = context;
            _currentUserService = currentUserService;
            _tagService = tagService;
        }

        public async Task<PagedResponse<ReviewResponse>> GetAllReviewsAsync(int page, int pageSize)
        {
            (page, pageSize) = Pagination.CheckPageDefaults(page, pageSize);
            var userId = await _currentUserService.GetCurrentUserIdAsync();

            var query = ReviewsForUser(userId);
            var totalReviewCount = await query.CountAsync();
            var reviews = await query.OrderByDescending(r => r.UpdatedAt).ThenBy(r => r.ReviewId).Skip((page-1) * pageSize).Take(pageSize).ToListAsync();

            return new PagedResponse<ReviewResponse> { Items = reviews.Select(r => r.ToResponse()).ToList(), Page = page, PageSize = pageSize, TotalCount = totalReviewCount };
        }

        public async Task<ReviewDetailedResponse> GetReviewByIdAsync(int reviewId)
        {
            var userId = await _currentUserService.GetCurrentUserIdAsync();
            var review = await ReviewsForUser(userId).Include(r => r.AppUser).Include(r => r.Book).FirstOrDefaultAsync(r => r.ReviewId == reviewId);
            if(review == null)
            {
                throw new ReviewNotFoundException(reviewId);
            }
            return review.ToDetailedResponse();
        }

        public async Task<ReviewResponse> CreateReviewAsync(CreateReviewRequest request)
        {
            var currentUserId = await _currentUserService.GetCurrentUserIdAsync();
            var review = request.ToEntity(currentUserId);
            var desired = TagNames.DesiredTags(request.LikeTags, request.DislikeTags);

            var book = await _context.Books.AnyAsync(b => b.BookId == request.BookId);

            if(!book)
            {
                throw new BookNotFoundException(request.BookId);
            }

            await UpdateTags(review, desired);
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return review.ToResponse();
           
        }

        public async Task<ReviewResponse> UpdateReviewAsync(int id, UpdateReviewRequest request)
        {
            var currentUserId = await _currentUserService.GetCurrentUserIdAsync();
            var currentReview = await _context.Reviews.Include(r => r.ReviewTags)
                .ThenInclude(rt => rt.Tag)
                .FirstOrDefaultAsync(r => r.ReviewId == id && r.AppUserId == currentUserId);
            if (currentReview == null)
            {
                throw new ReviewNotFoundException(id);
            }
            var book = await _context.Books.AnyAsync(b => b.BookId == request.BookId);
            if (!book)
            {
                throw new BookNotFoundException(request.BookId);
            }
            if (request.StartDate > request.EndDate)
            {
                throw new ReviewInvalidDataException();
            }

            currentReview.UpdateFrom(request);

            var desired = TagNames.DesiredTags(request.LikeTags, request.DislikeTags);

            await UpdateTags(currentReview, desired);

            await _context.SaveChangesAsync();
            return currentReview.ToResponse();


        }
           
        public async Task DeleteReviewAsync(int reviewId)
        {
            var currentUserId = await _currentUserService.GetCurrentUserIdAsync();
            var deleted = await _context.Reviews
                .Where(r => r.ReviewId == reviewId && r.AppUserId == currentUserId)
                .ExecuteDeleteAsync();

            if( deleted == 0)
            {
                throw new ReviewNotFoundException(reviewId);
            }

        }

        private IQueryable<Review> ReviewsForUser(int userId)
        {
            return _context.Reviews
                .AsNoTracking()
                .Where(r => r.AppUserId == userId)
               .Include(r => r.ReviewTags).ThenInclude(rt => rt.Tag)
               .AsSplitQuery();
        }

        private async Task UpdateTags(Review review, Dictionary<string, bool> desired)
        {
            var tags = await _tagService.GetOrCreateTagsAsync(desired.Keys);
            var tagsByName = tags.ToDictionary(t => t.Name);

            var toRemove = review.ReviewTags
                .Where(rt => !desired.ContainsKey(rt.Tag.Name))
                .ToList();

            _context.ReviewTags.RemoveRange(toRemove);

            foreach (var (name, likeFlag) in desired)
            {
                var link = review.ReviewTags.FirstOrDefault(rt => rt.Tag.Name == name);

                if (link != null)
                {
                    link.LikeFlag = likeFlag;
                }
                else
                {
                    review.ReviewTags.Add(new ReviewTag
                    {
                        Tag = tagsByName[name],
                        LikeFlag = likeFlag
                    });
                }
            }
            
        } 


    }
}
