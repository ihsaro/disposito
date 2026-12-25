using System.Net;

namespace Disposito.Web.Api;

/// <summary>
/// Refusal of the API, along with messages that can be shown to the user
/// </summary>
public record ApiError(IReadOnlyList<string> Messages, HttpStatusCode Status);
