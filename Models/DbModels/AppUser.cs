
namespace BookTracker.Models.DbModels
{
    public class AppUser
    {
        public int AppUserId { get; set; }

        public string Username { get; set; } = "";
        public string IdentityId { get; set; } = "";

        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        public Settings Settings { get; set; } = null!;
    }
}
