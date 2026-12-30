using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

/// <summary>Data a client sends to create or update a user.</summary>
public class UserRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    [Required, StringLength(254)]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Email must be a valid email address.")]
    public string? Email { get; set; }

    [Required, StringLength(50, MinimumLength = 2)]
    public string? Department { get; set; }

    /// <summary>Trims surrounding spaces so they cannot bypass the length rules.</summary>
    public UserRequest Normalize() => new()
    {
        Name = Name?.Trim(),
        Email = Email?.Trim(),
        Department = Department?.Trim()
    };

    public Dictionary<string, string[]> Validate()
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(this, new ValidationContext(this), results, validateAllProperties: true);

        return results
            .GroupBy(r => r.MemberNames.First())
            .ToDictionary(g => g.Key, g => g.Select(r => r.ErrorMessage!).ToArray());
    }
}
