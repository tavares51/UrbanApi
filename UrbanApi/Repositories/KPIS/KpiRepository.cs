using Microsoft.EntityFrameworkCore;
using UrbanApi.Context;
using UrbanApi.Models;

namespace UrbanApi.Repositories.KPIS
{
    public class KpiRepository : IKpiRepository
    {
        private readonly AppDbContext _context;

        public KpiRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Chamado>> GetChamadosAsync()
        {
            return await _context.Chamado.ToListAsync();
        }
    }
}
