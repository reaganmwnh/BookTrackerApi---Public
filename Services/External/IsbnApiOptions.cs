using System.ComponentModel.DataAnnotations;

namespace BookTracker.Services.External
{
    public class IsbnApiOptions
    {
        
        public const string SectionName = "IsbnApi";
        [Required, Url]
        public string BaseUrl { get; set; } = string.Empty;
        [Required]
        public string ApiKey { get; set; } = string.Empty;
    }
}
