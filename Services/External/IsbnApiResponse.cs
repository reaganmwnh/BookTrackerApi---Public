using System.Text.Json.Serialization;

namespace BookTracker.Services.External
{
    public class IsbnApiResponse
    {
        [JsonPropertyName("book")]
        public IsbnApiBookDto? Book { get; set; }
    }
}
