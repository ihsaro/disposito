namespace Disposito.Domain.Architecture.Email;

public class EmailOptions
{
    public const string Section = "Email";

    /// <summary>
    /// Address of the SMTP server
    /// </summary>
    public string Host { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
    public int Port { get; set; }

    /// <summary>
    /// Address the emails come from, which the SMTP server has to accept
    /// </summary>
    public string SenderAddress { get; set; } = string.Empty;

    public string SenderName { get; set; } = string.Empty;

    /// <summary>
    /// User of the SMTP server, or nothing if it does not ask for one
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Whether to only send through an encrypted connection
    /// </summary>
    public bool UseTls { get; set; }

    /// <summary>
    /// Address of the website, as opened by the users, which the links of the emails lead to
    /// </summary>
    public string WebsiteUrl { get; set; } = string.Empty;
}
