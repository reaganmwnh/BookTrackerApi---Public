
namespace BookTracker.Models.DbModels
{
    public class Settings
    {
        public int SettingsId { get; set; }

        public bool Rating { get; set; } = true;

        public bool Notes { get; set; } = true;
        public bool Mood { get; set; } = true;

        public bool Speed { get; set; } = true;

        public bool Ownership { get; set; } = true;

        public bool Cost { get; set; } = true;

        public bool StartDate { get; set; } = true;

        public bool EndDate { get; set; } = true;

        public bool LikeTags { get; set; } = true;

        public bool DislikeTags { get; set; } = true;

        public bool Status { get; set; } = true;

        public bool ShareTagData { get; set; } = false;

        public bool AllowRecommendations { get; set; } = false;

        public int AppUserId { get; set; }

        public AppUser AppUser { get; set; } = null!;

    }
}
