using BookmarkManager.WinForms.Data;
using BookmarkManager.WinForms.Domain;
namespace BookmarkManager.WinForms.Services;

public class BookmarkService
{
    private readonly BookmarkRepository _repository;

    public BookmarkService(BookmarkRepository repository)
    {
        _repository = repository;
    }

    public Task<List<BookmarkModel>> ListAllAsync(int? groupId = null)
    {
        return _repository.GetAllAsync(groupId);
    }

    public async Task<BookmarkModel> SaveAsync(BookmarkModel bookmark)
    {
        Validate(bookmark.Title, bookmark.Url);

        var now = DateTime.UtcNow;
        bookmark.Title = bookmark.Title.Trim();
        bookmark.Url = bookmark.Url.Trim();
        bookmark.Description = string.IsNullOrWhiteSpace(bookmark.Description)
            ? null
            : bookmark.Description.Trim();

        if (bookmark.Id == 0)
        {
            bookmark.CreatedAt = now;
            bookmark.UpdatedAt = now;
            return await _repository.AddAsync(bookmark);
        }

        var existingBookmark = await _repository.GetByIdAsync(bookmark.Id);

        if (existingBookmark is null)
        {
            throw new KeyNotFoundException($"Não foi possível atualizar: Bookmark com Id {bookmark.Id} não existe.");
        }

        existingBookmark.Title = bookmark.Title;
        existingBookmark.Url = bookmark.Url;
        existingBookmark.Description = bookmark.Description;
        existingBookmark.GroupId = bookmark.GroupId;
        existingBookmark.UpdatedAt = now;

        return await _repository.UpdateAsync(existingBookmark);
    }

    public async Task DeleteAsync(int id)
    {
        var existingBookmark = await _repository.GetByIdAsync(id);

        if (existingBookmark is null)
        {
            throw new KeyNotFoundException($"Não foi possível excluir: Bookmark com Id {id} não existe.");
        }

        await _repository.DeleteAsync(existingBookmark);
    }

    private static void Validate(string title, string url)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("O título do Bookmark é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("A URL do Bookmark é obrigatória.");
        }

        bool isValidUri = Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uriResult)
                          && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);

        if (!isValidUri)
        {
            throw new ArgumentException("Informe uma URL válida começando com http:// ou https://.");
        }
    }
}