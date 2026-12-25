using System.Net;
using System.Net.Http.Headers;
using Disposito.SharedKernel.Constants;
using Microsoft.AspNetCore.Authentication;

namespace Disposito.Web.Authentication;

/// <summary>
/// Calls the API on behalf of the user who is logged in, with the role it is acting with
/// </summary>
public class AccessTokenHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken ct
    )
    {
        var context = httpContextAccessor.HttpContext;
        var token = context is null ? null : await context.GetTokenAsync(Session.AccessToken);

        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Headers.Add(Headers.ActiveRole, context!.User.ActiveRole);
        }

        var response = await base.SendAsync(request, ct);

        // Without a token, it is the credentials being refused while logging in.
        if (token is not null && response.StatusCode == HttpStatusCode.Unauthorized)
        {
            response.Dispose();
            throw new SessionExpiredException();
        }

        return response;
    }
}
