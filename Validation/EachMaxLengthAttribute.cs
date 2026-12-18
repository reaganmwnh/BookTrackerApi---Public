using System.ComponentModel.DataAnnotations;

namespace BookTracker.Validation
{

    public class EachMaxLengthAttribute : ValidationAttribute
    {
        public int Max { get; }

        public EachMaxLengthAttribute(int max)
        {
            Max = max;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }
            if (value is not IEnumerable<string?> items)
            {
                throw new InvalidOperationException("EachMaxLength can only be used on a list of strings");
            }

            foreach (var item in items)
            {
                if (item is null) return new ValidationResult("Each tag must not be null", new[] { validationContext.MemberName! });
                if (item.Trim().Length > 50)
                {
                    return new ValidationResult($"Each tag must be {Max} characters or fewer", new[] { validationContext.MemberName! });
                }
            }
            return ValidationResult.Success;
        }
    }
}
