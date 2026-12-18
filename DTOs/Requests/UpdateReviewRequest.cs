using BookTracker.Models.DbModels;
using BookTracker.Services.Internal;
using BookTracker.Validation;
using System.ComponentModel.DataAnnotations;

namespace BookTracker.DTOs.Requests
{
    public class UpdateReviewRequest
    {
        [Range(1, int.MaxValue)]
        public int BookId { get; set; }
        [Range(1, 5)]
        public int? Rating { get; set; }

        public string? Notes { get; set; }

        [MaxLength(50)]
        [EachMaxLength(TagNames.MaxTagLength)]
        public List<string> LikeTags { get; set; } = new List<string>();
       
        [MaxLength(50)]
        [EachMaxLength(TagNames.MaxTagLength)]
        public List<string> DislikeTags { get; set; } = new List<string>();

        [EnumDataType(typeof(Mood))]
        public int? Mood { get; set; }

        [EnumDataType(typeof(ReadingSpeed))]
        public int? Speed { get; set; }
       
        [EnumDataType(typeof(Ownership))]
        public byte? Ownership { get; set; }

        [Range(0, 99999999.99)]
        public decimal? Cost { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [EnumDataType(typeof(ReadingStatus))]
        public int? Status { get; set; }
        public bool IsPublic { get; set; } = false;
    }
}
