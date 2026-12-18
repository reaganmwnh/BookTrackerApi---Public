namespace BookTracker.Models.DbModels
{
    public class Tag
    {
        public int TagId { get; set; }
        public string Name { get; set; } = null!;

        public ICollection<ReviewTag> ReviewTags { get; set; } = new List<ReviewTag>();
    }
}
