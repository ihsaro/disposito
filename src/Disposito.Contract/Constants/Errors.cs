namespace Disposito.Contract.Constants;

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

    /* Session */
    public const string NoAuthenticatedUser = "NoAuthenticatedUser";
    public const string NoRequestInProgress = "NoRequestInProgress";
}
