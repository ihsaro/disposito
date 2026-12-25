namespace Disposito.Web.Display;

public static class ItemIds
{
    /// <summary>
    /// Reads the ids sent by a button, which are separated by commas as it only has a single value
    /// </summary>
    public static List<int> Read(string? itemIds)
    {
        List<int> ids = [];

        foreach (var itemId in itemIds?.Split(',') ?? [])
        {
            if (int.TryParse(itemId, out var id))
                ids.Add(id);
        }

        return ids;
    }
}
