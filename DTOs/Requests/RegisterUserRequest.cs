using System.ComponentModel.DataAnnotations;

namespace BookTracker.DTOs.Requests
{
    public class RegisterUserRequest
    {
        [StringLength(50, MinimumLength = 3)]
        [Required]
        public required string Username { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [Required]
        public required string Password { get; set; }
    }
}
