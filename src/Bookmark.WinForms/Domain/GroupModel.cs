
using BookmarkManager.WinForms.Domain;

namespace Bookmark.WinForms.Domain
{
    public class GroupModel
    {
        public int Id { get; set; } 
        public string Name { get; set; } = string.Empty;
        public int Sequence { get; set; }
        public ICollection<BookmarkModel> Bookmarks { get; set; } = new List<BookmarkModel>();
    }
}
