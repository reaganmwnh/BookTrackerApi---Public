namespace BookTracker.DTOs.Requests
{
    public class UpdateSettingsRequest
    {
        public bool Rating { get; set; }

        public bool Notes { get; set; }

        public bool Mood { get; set; }

        public bool Speed { get; set; }

        public bool Ownership { get; set; }

        public bool Cost { get; set; }
        public bool Status { get; set; }

        public bool StartDate { get; set; }

        public bool EndDate { get; set; }

        public bool LikeTags { get; set; }

        public bool DislikeTags { get; set; }
        public bool ShareTagData { get; set; }
        public bool AllowRecommendations { get; set; }

    }
}
