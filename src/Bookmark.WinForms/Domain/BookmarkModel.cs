using Bookmark.WinForms.Domain;

namespace BookmarkManager.WinForms.Domain;

public class BookmarkModel{
    public int Id {get; set; }
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int GroupId { get; set; }
    public GroupModel Group { get; set; } = null!;
}