using BookTracker.DTOs.Requests;
using BookTracker.DTOs.Responses;
using BookTracker.Services.Internal;
using Microsoft.AspNetCore.Mvc;

namespace BookTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly ISettingsService _settingsService;

        public SettingsController(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        /// <summary>
        /// Returns the current user's settings
        /// </summary>
        /// <returns>404 when settings are missing</returns>
        [HttpGet("get-current-user-settings")]
        public async Task<ActionResult<SettingsResponse>> GetCurrentUserSettings()
        {
            var settings = await _settingsService.GetCurrentUserSettingsAsync();
            return settings;
        }

        /// <summary>
        /// Update the current user's settings
        /// </summary>
        /// <param name="request">Settings Request</param>
        /// <returns>404 when settings are missing</returns>
        [HttpPut("update-current-user-settings")]
        public async Task<ActionResult<SettingsResponse>> UpdateCurrentUserSettings(UpdateSettingsRequest request)
        {
            var settings = await _settingsService.UpdateCurrentUserSettingsAsync(request);
            return settings;
        }
    }
}
