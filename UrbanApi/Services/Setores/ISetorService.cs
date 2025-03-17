using UrbanApi.Models;

namespace UrbanApi.Services.Setores
{
    public interface ISetorService
    {
        Task<bool> AlterarAsync(Setor setor);
        Task<bool> DeletarAsync(Guid id);
        Task<Setor?> InserirAsync(Setor setor);
        Task<Setor?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Setor>> ObterTodosAsync();
        Task<bool> AssociarChefeAsync(Guid setorId, Guid chefeId);
        Task<bool> AdicionarUsuariosAoSetorAsync(Guid setorId, List<Guid> usuariosIds);
    }
}
