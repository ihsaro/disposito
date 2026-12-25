namespace Disposito.Web.Api;

public class ApiOptions
{
    public const string Section = "Api";

    /// <summary>
    /// Address of the API, as reached from this server and not from the browser
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;
}
