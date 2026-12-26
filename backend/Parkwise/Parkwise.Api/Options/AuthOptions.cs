namespace Parkwise.Api.Options;

public class AuthOptions
{
    public const string SectionName = "Auth";
    public string PasswordResetPassKey { get; set; } = string.Empty;
}

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "Parkwise.Api";
    public string Audience { get; set; } = "Parkwise.Web";
    public int ExpiryMinutes { get; set; } = 480;
}

public class SmtpOptions
{
    public const string SectionName = "Smtp";
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "Parkwise";
    public bool UseSsl { get; set; } = false;
}
