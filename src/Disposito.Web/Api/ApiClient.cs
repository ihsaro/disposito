using System.Net.Mime;
using Disposito.SharedKernel.Contracts.Authentication;
using Disposito.SharedKernel.Contracts.Events;
using Disposito.SharedKernel.Contracts.Items;
using Disposito.SharedKernel.Contracts.Settings;
using Disposito.SharedKernel.Contracts.Users;

namespace Disposito.Web.Api;

public class ApiClient(HttpClient http)
{
    /* Authentication */
    public Task<ApiResult<LoginResponse>> ChangePassword(
        ChangePasswordRequest request,
        CancellationToken ct
    ) => Send<LoginResponse>(HttpMethod.Post, "authentication/change-password", ct, request);

    public Task<ApiError?> ConfirmEmail(ConfirmEmailRequest request, CancellationToken ct) =>
        Send(HttpMethod.Post, "authentication/confirm-email", ct, request);

    public Task<ApiError?> ForgotPassword(ForgotPasswordRequest request, CancellationToken ct) =>
        Send(HttpMethod.Post, "authentication/forgot-password", ct, request);

    public Task<ApiResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct) =>
        Send<LoginResponse>(HttpMethod.Post, "authentication/login", ct, request);

    public Task<ApiResult<UserResponse>> Register(RegisterRequest request, CancellationToken ct) =>
        Send<UserResponse>(HttpMethod.Post, "authentication/register", ct, request);

    public Task<ApiError?> ResendConfirmation(
        ResendConfirmationRequest request,
        CancellationToken ct
    ) => Send(HttpMethod.Post, "authentication/resend-confirmation", ct, request);

    public Task<ApiError?> ResetPassword(ResetPasswordRequest request, CancellationToken ct) =>
        Send(HttpMethod.Post, "authentication/reset-password", ct, request);

    /* Events */
    public Task<ApiResult<EventResponse>> CreateEvent(
        UpsertEventRequest request,
        CancellationToken ct
    ) => Send<EventResponse>(HttpMethod.Post, "events", ct, request);

    public Task<ApiError?> DeleteEvent(int eventId, CancellationToken ct) =>
        Send(HttpMethod.Delete, $"events/{eventId}", ct);

    public Task<ApiResult<EventResponse>> GetEvent(int eventId, CancellationToken ct) =>
        Send<EventResponse>(HttpMethod.Get, $"events/{eventId}", ct);

    public Task<ApiResult<List<ItemResponse>>> ListEventItems(int eventId, CancellationToken ct) =>
        Send<List<ItemResponse>>(HttpMethod.Get, $"events/{eventId}/items", ct);

    public Task<ApiResult<List<EventResponse>>> ListEvents(CancellationToken ct) =>
        Send<List<EventResponse>>(HttpMethod.Get, "events", ct);

    public Task<ApiResult<EventResponse>> UpdateEvent(
        int eventId,
        UpsertEventRequest request,
        CancellationToken ct
    ) => Send<EventResponse>(HttpMethod.Put, $"events/{eventId}", ct, request);

    public async Task<ApiError?> UploadItems(
        int eventId,
        IFormFileCollection files,
        CancellationToken ct
    )
    {
        using var content = new MultipartFormDataContent();

        foreach (var file in files)
            content.Add(new StreamContent(file.OpenReadStream()), "files", file.FileName);

        return await Send(HttpMethod.Post, $"events/{eventId}/items", ct, content);
    }

    /* Items */
    public Task<ApiError?> ApproveItems(IReadOnlyList<int> itemIds, CancellationToken ct) =>
        SendItems("items/approve", itemIds, ct);

    public Task<ApiError?> DeleteItems(IReadOnlyList<int> itemIds, CancellationToken ct) =>
        SendItems("items/delete", itemIds, ct);

    /// <summary>
    /// Requests the files of several items as a zip file, leaving its content to be read from the
    /// response
    /// </summary>
    /// <returns>Response of the API, to be disposed of by the caller</returns>
    public async Task<HttpResponseMessage> GetItemArchive(
        IReadOnlyList<int> itemIds,
        CancellationToken ct
    )
    {
        using var request = CreateRequest(
            HttpMethod.Post,
            "items/download",
            new SelectedItemsRequest { ItemIds = itemIds }
        );

        return await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
    }

    /// <summary>
    /// Requests the file of an item, leaving its content to be read from the response
    /// </summary>
    /// <param name="itemId">Id of the item</param>
    /// <param name="action">Either content or download</param>
    /// <param name="range">Part of the file asked by the browser, if not all of it</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Response of the API, to be disposed of by the caller</returns>
    public async Task<HttpResponseMessage> GetItemFile(
        int itemId,
        string action,
        string? range,
        CancellationToken ct
    )
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"items/{itemId}/{action}");

        if (!string.IsNullOrEmpty(range))
            request.Headers.TryAddWithoutValidation("Range", range);

        return await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
    }

    public Task<ApiError?> RevokeItemApprovals(IReadOnlyList<int> itemIds, CancellationToken ct) =>
        SendItems("items/revoke-approval", itemIds, ct);

    /* Settings */
    public Task<ApiResult<SettingsResponse>> GetSettings(CancellationToken ct) =>
        Send<SettingsResponse>(HttpMethod.Get, "settings", ct);

    public Task<ApiError?> UpdateSettings(UpdateSettingsRequest request, CancellationToken ct) =>
        Send(HttpMethod.Put, "settings", ct, request);

    /* Users */
    public Task<ApiError?> ApproveUser(int userId, CancellationToken ct) =>
        Send(HttpMethod.Put, $"users/{userId}/approval", ct);

    public Task<ApiResult<UserResponse>> CreateAdmin(
        CreateAdminRequest request,
        CancellationToken ct
    ) => Send<UserResponse>(HttpMethod.Post, "users/admins", ct, request);

    public Task<ApiError?> DeleteOwnAccount(
        DeleteOwnAccountRequest request,
        CancellationToken ct
    ) => Send(HttpMethod.Post, "authentication/delete-account", ct, request);

    public Task<ApiError?> DeleteUser(int userId, CancellationToken ct) =>
        Send(HttpMethod.Delete, $"users/{userId}", ct);

    public Task<ApiResult<UserResponse>> GetUser(int userId, CancellationToken ct) =>
        Send<UserResponse>(HttpMethod.Get, $"users/{userId}", ct);

    public Task<ApiResult<List<ItemResponse>>> ListUserItems(int userId, CancellationToken ct) =>
        Send<List<ItemResponse>>(HttpMethod.Get, $"users/{userId}/items", ct);

    public Task<ApiResult<List<UserResponse>>> ListUsers(CancellationToken ct) =>
        Send<List<UserResponse>>(HttpMethod.Get, "users", ct);

    public Task<ApiError?> MakeAdmin(int userId, CancellationToken ct) =>
        Send(HttpMethod.Put, $"users/{userId}/admin", ct);

    public Task<ApiError?> RevokeAdmin(int userId, CancellationToken ct) =>
        Send(HttpMethod.Delete, $"users/{userId}/admin", ct);

    private static async Task<ApiError> ReadError(
        HttpResponseMessage response,
        CancellationToken ct
    )
    {
        // Errors raised before reaching an endpoint, such as a forbidden access, have no content.
        var isJson =
            response.Content.Headers.ContentType?.MediaType == MediaTypeNames.Application.Json;
        var body = isJson ? await response.Content.ReadFromJsonAsync<ErrorBody>(ct) : null;

        return body?.Messages is { Count: > 0 } messages
            ? new ApiError(ErrorMessages.Describe(messages), response.StatusCode)
            : new ApiError([ErrorMessages.Describe(response.StatusCode)], response.StatusCode);
    }

    private async Task<ApiResult<T>> Send<T>(
        HttpMethod method,
        string path,
        CancellationToken ct,
        object? body = null
    )
    {
        using var request = CreateRequest(method, path, body);
        using var response = await http.SendAsync(request, ct);

        if (!response.IsSuccessStatusCode)
            return await ReadError(response, ct);

        return await response.Content.ReadFromJsonAsync<T>(ct)
            ?? throw new InvalidOperationException($"The API answered {method} {path} with null.");
    }

    private async Task<ApiError?> Send(
        HttpMethod method,
        string path,
        CancellationToken ct,
        object? body = null
    )
    {
        using var request = CreateRequest(method, path, body);
        using var response = await http.SendAsync(request, ct);

        return response.IsSuccessStatusCode ? null : await ReadError(response, ct);
    }

    private Task<ApiError?> SendItems(
        string path,
        IReadOnlyList<int> itemIds,
        CancellationToken ct
    ) => Send(HttpMethod.Post, path, ct, new SelectedItemsRequest { ItemIds = itemIds });

    private static HttpRequestMessage CreateRequest(HttpMethod method, string path, object? body) =>
        new(method, path)
        {
            Content = body switch
            {
                null => null,
                HttpContent content => content,
                _ => JsonContent.Create(body, body.GetType()),
            },
        };

    private record ErrorBody(List<string>? Messages);
}
