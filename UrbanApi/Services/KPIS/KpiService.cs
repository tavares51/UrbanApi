using UrbanApi.Repositories.KPIS;

namespace UrbanApi.Services.KPIS
{
    public class KpiService : IKpiService
    {
        private readonly IKpiRepository _kpiRepository;

        public KpiService(IKpiRepository kpiRepository)
        {
            _kpiRepository = kpiRepository;
        }

        public async Task<object> GetKPIsAsync()
        {
            var chamados = await _kpiRepository.GetChamadosAsync();

            var kpis = new
            {
                ChamadosPorStatus = chamados
                    .GroupBy(c => c.Status)
                    .Select(g => new { Status = g.Key.ToString(), Quantidade = g.Count() })
                    .ToList(),

                ChamadosPorGravidade = chamados
                    .GroupBy(c => c.Gravidade)
                    .Select(g => new { Gravidade = g.Key.ToString(), Quantidade = g.Count() })
                    .ToList(),

                UsuariosComMaisChamados = chamados
                    .GroupBy(c => c.UsuarioId)
                    .Select(g => new { UsuarioId = g.Key, Quantidade = g.Count() })
                    .OrderByDescending(u => u.Quantidade)
                    .Take(5) // Top 5 usuários com mais chamados
                    .ToList(),

                ChamadosPorCategoria = chamados
                    .GroupBy(c => c.CategoriaId)
                    .Select(g => new { CategoriaId = g.Key, Quantidade = g.Count() })
                    .ToList()
            };

            return kpis;
        }
    }
}
