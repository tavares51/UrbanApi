using UrbanApi.Models;

namespace UrbanApi.Repositories.Historico
{
    public interface IHistoricoStatusRepository
    {
        Task<IEnumerable<HistoricoStatus>> ObterPorChamadoIdAsync(Guid chamadoId);
        Task AdicionarAsync(HistoricoStatus historico);
    }
}
