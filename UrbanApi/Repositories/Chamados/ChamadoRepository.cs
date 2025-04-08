using Microsoft.EntityFrameworkCore;
using UrbanApi.Context;
using UrbanApi.Models;

namespace UrbanApi.Repositories.Chamados
{
    public class ChamadoRepository : IChamadoRepository
    {
        private readonly AppDbContext _context;

        public ChamadoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AlterarAsync(Chamado chamado)
        {
            _context.Chamado.Update(chamado);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeletarAsync(Guid id)
        {
            var entity = await ObterPorIdAsync(id);
            if (entity == null) return false;

            _context.Chamado.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Chamado?> InserirAsync(Chamado chamado)
        {
            await _context.Chamado.AddAsync(chamado);
            await _context.SaveChangesAsync();
            return chamado;
        }

        public async Task<Chamado?> ObterPorIdAsync(Guid id)
        {
            return await _context.Chamado.FindAsync(id);
        }

        public async Task<IEnumerable<Chamado>> ObterTodosAsync()
        {
            return await _context.Chamado.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<Chamado>> ObterTodosPorUsuario(Guid userId)
        {
            return await _context.Chamado.Where(c => c.UsuarioId == userId).ToListAsync();
        }

        public async Task<Chamado?> ObterUltimoChamadoUsuario(Guid userId)
        {
            return await _context.Chamado
                .Where(c => c.UsuarioId == userId && c.CodigoRastreamento != null)
                .OrderByDescending(c => c.CodigoRastreamento)
                .FirstOrDefaultAsync();
        }
    }
}
