using UrbanApi.Models;

namespace UrbanApi.Services.Chamados
{
    public interface IChamadoService
    {
        Task<bool> AlterarAsync(Chamado chamado);
        Task<bool> DeletarAsync(Guid id);
        Task<Chamado?> InserirAsync(Chamado chamado);
        Task<Chamado?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Chamado>> ObterTodosAsync();
        Task<IEnumerable<Chamado>> ObterTodosPorUsuario(Guid userId);
        Task<Chamado?> ObterUltimoChamadoUsuario(Guid userId);
    }
}
