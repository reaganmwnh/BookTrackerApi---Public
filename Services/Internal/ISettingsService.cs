using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;

namespace BookTracker.Services.Internal
{
    public interface ISettingsService
    {
        Task<SettingsResponse> GetCurrentUserSettingsAsync();
        Task<SettingsResponse> UpdateCurrentUserSettingsAsync(UpdateSettingsRequest request);
    }
}
