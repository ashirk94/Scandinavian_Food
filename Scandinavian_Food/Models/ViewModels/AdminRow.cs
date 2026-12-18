namespace Scandinavian_Food.Models.ViewModels
{
    /// <summary>A moderation table row: an item plus the text of the post it belongs to.</summary>
    public record AdminRow<T>(T Item, string PostText);
}
