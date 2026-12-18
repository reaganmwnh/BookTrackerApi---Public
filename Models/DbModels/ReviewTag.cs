
namespace BookTracker.Models.DbModels
{
    public class ReviewTag
    {
        public int ReviewId { get; set; }
        public int TagId { get; set; }
        public bool LikeFlag { get; set; } = true;
        public Review Review { get; set; } = null!;
        public Tag Tag { get; set; } = null!;
    }
}
