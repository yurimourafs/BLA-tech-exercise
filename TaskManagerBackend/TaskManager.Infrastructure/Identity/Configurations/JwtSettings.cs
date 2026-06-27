using System.ComponentModel.DataAnnotations;

namespace TaskManager.Infrastructure.Identity.Configurations;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    [Required(AllowEmptyStrings = false)]
    public string Secret { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    public string Issuer { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    public string Audience { get; init; } = string.Empty;

    [Range(5, 1440, ErrorMessage = "Expiration must be 5 minutes to 1 day max.")]
    public int ExpirationMinutes { get; init; } = 60;
}
