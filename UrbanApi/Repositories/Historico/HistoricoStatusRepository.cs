using Microsoft.EntityFrameworkCore;
using UrbanApi.Context;
using UrbanApi.Models;

namespace UrbanApi.Repositories.Historico
{
    public class HistoricoStatusRepository : IHistoricoStatusRepository
    {
        private readonly AppDbContext _context;
        public HistoricoStatusRepository(AppDbContext context) {
            _context = context;
        }
        public async Task AdicionarAsync(HistoricoStatus historico)
        {
            await _context.HistoricoStatus.AddAsync(historico);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<HistoricoStatus>> ObterPorChamadoIdAsync(Guid chamadoId)
        {
            return await _context.HistoricoStatus
                     .Where(h => h.ChamadoId == chamadoId)
                     .OrderByDescending(h => h.DataAlteracao)
                     .ToListAsync(); 
        }
    }
}
