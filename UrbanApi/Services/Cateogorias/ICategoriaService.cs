using UrbanApi.Models;

namespace UrbanApi.Services.Cateogorias
{
    public interface ICategoriaService
    {
        Task<bool> AlterarAsync(Categoria categoria);
        Task<bool> DeletarAsync(Guid id);
        Task<Categoria?> InserirAsync(Categoria categoria);
        Task<Categoria?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Categoria>> ObterTodosAsync();
    }
}
