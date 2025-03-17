using UrbanApi.Models;

namespace UrbanApi.Repositories.Setores
{
    public interface ISetorRepository
    {
        Task<bool> AlterarAsync(Setor setor);
        Task<bool> DeletarAsync(Guid id);
        Task<Setor?> InserirAsync(Setor setor);
        Task<Setor?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Setor>> ObterTodosAsync();
    }
}
