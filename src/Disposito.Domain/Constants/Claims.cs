namespace Disposito.Domain.Constants;

public static class Claims
{
    public const string Role = "role";

    /// <summary>
    /// Changes along with the password of the user, which ends the sessions started before
    /// </summary>
    public const string SessionStamp = "session_stamp";
}
