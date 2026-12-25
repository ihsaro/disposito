using Disposito.SharedKernel.Contracts.Items;

namespace Disposito.Web.Display;

/// <summary>
/// Ways of looking at the items of an event, as found in the address of the page
/// </summary>
public static class ItemView
{
    public const string Gallery = "gallery";
    public const string Mine = "mine";
    public const string Review = "review";

    public static List<ItemResponse> Select(
        this IEnumerable<ItemResponse> items,
        string? view,
        int userId
    ) =>
        [
            .. items.Where(x =>
                view switch
                {
                    Gallery => x.IsApproved,
                    Mine => x.UploadedBy == userId,
                    Review => !x.IsApproved,
                    _ => true,
                }
            ),
        ];
}
