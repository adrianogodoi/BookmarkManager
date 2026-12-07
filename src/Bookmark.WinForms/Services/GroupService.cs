using Bookmark.WinForms.Domain;
using BookmarkManager.WinForms.Data;
namespace BookmarkManager.WinForms.Services;

public class GroupService
{
    private readonly GroupRepository _repository;

    public GroupService(GroupRepository repository)
    {
        _repository = repository;
    }

    public async Task<GroupModel> SaveAsync(int id, string name, int sequence)
    {
        Validate(name);

        var cleanName = name.Trim();

        if (id == 0)
        {
            var newGroup = new GroupModel
            {
                Name = cleanName,
                Sequence = sequence
            };

            return await _repository.AddAsync(newGroup);
        }

        var existingGroup = await _repository.GetByIdAsync(id);

        if (existingGroup is null)
        {
            throw new KeyNotFoundException($"Não foi possível atualizar: Group com Id {id} não existe.");
        }

        existingGroup.Name = cleanName;
        existingGroup.Sequence = sequence;

        return await _repository.UpdateAsync(existingGroup);
    }

    public async Task DeleteAsync(int id)
    {
        var existingGroup = await _repository.GetByIdAsync(id);

        if (existingGroup is null)
        {
            throw new KeyNotFoundException($"Não foi possível excluir: Group com Id {id} não existe.");
        }

        if (await _repository.HasBookmarksAsync(id))
        {
            throw new InvalidOperationException(
                $"O grupo \"{existingGroup.Name}\" possui bookmarks. Mova ou exclua os bookmarks antes de excluir o grupo.");
        }

        await _repository.DeleteAsync(existingGroup);
    }

    public Task<List<GroupModel>> ListAllAsync()
    {
        return _repository.GetAllAsync();
    }

    private static void Validate(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("O nome do grupo é obrigatório.");
        }
    }
}