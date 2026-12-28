using System.Net;
using Disposito.SharedKernel.Constants;

namespace Disposito.Web.Api;

public static class ErrorMessages
{
    private static readonly Dictionary<string, string> Messages = new()
    {
        [Errors.AccountLockedOut] = "Too many attempts. Wait a few minutes, then try again.",
        [Errors.AccountNotApproved] =
            "An admin still has to approve your account. You'll get an email once they do.",
        [Errors.CannotDeleteOwnAccount] =
            "Admins can't delete their own account. Ask another admin to revoke your admin rights first.",
        [Errors.CannotRevokeOwnAdminRights] = "You can't revoke your own admin rights.",
        [Errors.EmailNotConfirmed] = "The email of this account isn't confirmed yet.",
        [Errors.EmailNotSent] = "The email couldn't be sent. Please try again in a minute.",
        [Errors.EmailSentRecently] = "You just asked for a link. Wait a minute, then try again.",
        [Errors.EventNotFound] = "This event doesn't exist anymore.",
        [Errors.InvalidCredentials] = "The email or password is incorrect.",
        [Errors.InvalidCurrentPassword] = "The current password is incorrect.",
        [Errors.InvalidEventDates] = "The event can't end before it starts.",
        [Errors.InvalidEventName] = "Give the event a name.",
        [Errors.InvalidItemType] = "Only photos and videos can be uploaded.",
        [Errors.InvalidLink] = "This link doesn't work anymore.",
        [Errors.InvalidPerPersonItemLimit] = "The number of shots has to be at least 1.",
        [Errors.InvalidPerPersonMegabyteLimit] = "The size has to be at least 1 MB.",
        [Errors.ItemLimitExceeded] = "That's more than the shots you have left.",
        [Errors.ItemNotFound] = "Already deleted, so there was nothing left to change.",
        [Errors.MultipleUploadLimits] = "Limit the uploads by number or by size, not both.",
        [Errors.NoItemSelected] = "Select at least one photo or video.",
        [Errors.NoItemUploaded] = "Choose at least one photo or video.",
        [Errors.SizeLimitExceeded] = "That's more than the space you have left.",
        [Errors.UserNotFound] = "This account doesn't exist anymore.",
    };

    /// <summary>
    /// Turns the messages of the API into sentences, keeping the ones that already are
    /// </summary>
    public static IReadOnlyList<string> Describe(IReadOnlyList<string> messages)
    {
        // The email is also the user name, so the same problem would be reported twice.
        var isEmailReported = messages.Any(x => x.StartsWith("Email "));

        return
        [
            .. messages
                .Where(x => !isEmailReported || !x.StartsWith("Username "))
                .Select(x => Messages.GetValueOrDefault(x, x)),
        ];
    }

    /// <summary>
    /// Message for the errors that come without any
    /// </summary>
    public static string Describe(HttpStatusCode status) =>
        status switch
        {
            HttpStatusCode.Forbidden =>
                "You're not allowed to do this. If your role just changed, log out and in again.",
            HttpStatusCode.NotFound => "This doesn't exist anymore.",
            HttpStatusCode.RequestEntityTooLarge =>
                "That's too much for one upload. Try fewer or smaller files.",
            _ => "Something went wrong. Please try again.",
        };
}
