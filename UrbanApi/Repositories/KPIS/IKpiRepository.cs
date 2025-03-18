using UrbanApi.Models;

namespace UrbanApi.Repositories.KPIS
{
    public interface IKpiRepository
    {
        Task<List<Chamado>> GetChamadosAsync();
    }
}
