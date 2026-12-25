namespace Disposito.SharedKernel.Constants;

public static class Errors
{
    /* Authentication */
    public const string AccountLockedOut = "AccountLockedOut";
    public const string InvalidCredentials = "InvalidCredentials";

    /* Events */
    public const string EventNotFound = "EventNotFound";
    public const string InvalidEventDates = "InvalidEventDates";
    public const string InvalidEventName = "InvalidEventName";
    public const string InvalidPerPersonItemLimit = "InvalidPerPersonItemLimit";

    /* Items */
    public const string InvalidItemType = "InvalidItemType";
    public const string ItemLimitExceeded = "ItemLimitExceeded";
    public const string ItemNotFound = "ItemNotFound";
    public const string NoItemSelected = "NoItemSelected";
    public const string NoItemUploaded = "NoItemUploaded";

    /* Session */
    public const string NoAuthenticatedUser = "NoAuthenticatedUser";
    public const string NoRequestInProgress = "NoRequestInProgress";

    /* Users */
    public const string CannotDeleteOwnAccount = "CannotDeleteOwnAccount";
    public const string UserNotFound = "UserNotFound";
}
