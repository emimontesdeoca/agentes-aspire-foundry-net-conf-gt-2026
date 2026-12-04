using System.ComponentModel.DataAnnotations;

namespace Web.Stories;

/// <summary>Request body for generating a short story from an idea.</summary>
public sealed record CreateStoryRequest : IValidatableObject
{
    [Required]
    [StringLength(500, MinimumLength = 1)]
    public required string Idea { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Idea))
        {
            yield return new ValidationResult("Idea must not be empty or whitespace.", [nameof(Idea)]);
        }
    }
}
