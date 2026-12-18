using BookTracker.DTOs.Responses;
using BookTracker.Models.DbModels;

namespace BookTracker.Mappings
{
    public static class UserMappingExtensions
    {

        public static AppUserResponse ToResponse(this AppUser user)
        {
            ArgumentNullException.ThrowIfNull(user);
            return new AppUserResponse
            {
                Id = user.AppUserId,
                Username = user.Username,
            };
        }
    }
}
