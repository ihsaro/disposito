namespace Disposito.SharedKernel.Constants;

public static class Errors
{
    /* Authentication */
    public const string AccountLockedOut = "AccountLockedOut";
    public const string AccountNotApproved = "AccountNotApproved";
    public const string EmailNotConfirmed = "EmailNotConfirmed";
    public const string InvalidCredentials = "InvalidCredentials";
    public const string InvalidCurrentPassword = "InvalidCurrentPassword";
    public const string InvalidLink = "InvalidLink";

    /* Emails */
    public const string EmailNotSent = "EmailNotSent";
    public const string EmailSentRecently = "EmailSentRecently";

    /* Events */
    public const string EventNotFound = "EventNotFound";
    public const string InvalidEventDates = "InvalidEventDates";
    public const string InvalidEventName = "InvalidEventName";
    public const string InvalidPerPersonItemLimit = "InvalidPerPersonItemLimit";
    public const string InvalidPerPersonMegabyteLimit = "InvalidPerPersonMegabyteLimit";
    public const string MultipleUploadLimits = "MultipleUploadLimits";

    /* Items */
    public const string InvalidItemType = "InvalidItemType";
    public const string ItemLimitExceeded = "ItemLimitExceeded";
    public const string ItemNotFound = "ItemNotFound";
    public const string NoItemSelected = "NoItemSelected";
    public const string NoItemUploaded = "NoItemUploaded";
    public const string SizeLimitExceeded = "SizeLimitExceeded";

    /* Session */
    public const string NoAuthenticatedUser = "NoAuthenticatedUser";
    public const string NoRequestInProgress = "NoRequestInProgress";

    /* Users */
    public const string CannotDeleteOwnAccount = "CannotDeleteOwnAccount";
    public const string CannotRevokeOwnAdminRights = "CannotRevokeOwnAdminRights";
    public const string UserNotFound = "UserNotFound";
}
