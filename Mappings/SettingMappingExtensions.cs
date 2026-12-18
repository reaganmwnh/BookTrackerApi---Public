using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;
using BookTracker.Models.DbModels;

namespace BookTracker.Mappings
{
    public static class SettingMappingExtensions
    {
        public static SettingsResponse ToResponse(this Settings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            return new SettingsResponse
            {
                Rating = settings.Rating,
                Notes = settings.Notes,
                Mood = settings.Mood,
                Speed = settings.Speed,
                Ownership = settings.Ownership,
                Cost = settings.Cost,
                Status = settings.Status,
                StartDate = settings.StartDate,
                EndDate = settings.EndDate,
                LikeTags = settings.LikeTags,
                DislikeTags = settings.DislikeTags,
                ShareTagData = settings.ShareTagData,
                AllowRecommendations = settings.AllowRecommendations
            };

        }

        public static void ApplyTo(this Settings setting, UpdateSettingsRequest request)
        {
            ArgumentNullException.ThrowIfNull(setting);
            ArgumentNullException.ThrowIfNull(request);
            setting.Rating = request.Rating;
            setting.Notes = request.Notes;
            setting.Mood = request.Mood;
            setting.Speed = request.Speed;
            setting.Ownership = request.Ownership;
            setting.Cost = request.Cost;
            setting.Status = request.Status;
            setting.StartDate = request.StartDate;
            setting.EndDate = request.EndDate;
            setting.LikeTags = request.LikeTags;
            setting.DislikeTags = request.DislikeTags;
            setting.ShareTagData = request.ShareTagData;
            setting.AllowRecommendations = request.AllowRecommendations;
        }
    }
}
