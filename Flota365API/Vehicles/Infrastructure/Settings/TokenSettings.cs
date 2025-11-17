namespace FlotaAPI.Shared.Infrastructure.Settings;

/// <summary>
/// Configuration settings for JWT Token generation (IAM Context).
/// </summary>
public class TokenSettings
{
    public string Secret { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public int ExpirationDays { get; set; }
}