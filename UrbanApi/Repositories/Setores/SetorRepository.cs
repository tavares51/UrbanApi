using Microsoft.EntityFrameworkCore;
using UrbanApi.Context;
using UrbanApi.Models;

namespace UrbanApi.Repositories.Setores
{
    public class SetorRepository : ISetorRepository
    {
        private readonly AppDbContext _context;
        public SetorRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<bool> AlterarAsync(Setor setor)
        {
            _context.Setor.Update(setor);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeletarAsync(Guid id)
        {
            var entity = await ObterPorIdAsync(id);
            if (entity == null) return false;

            _context.Setor.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Setor?> InserirAsync(Setor setor)
        {
            await _context.Setor.AddAsync(setor);
            await _context.SaveChangesAsync();
            return setor;
        }

        public async Task<Setor?> ObterPorIdAsync(Guid id)
        {
            return await _context.Setor
                .Include(e => e.Categoria)
                .Include(e => e.Usuarios) 
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<Setor>> ObterTodosAsync()
        {
            return await _context.Setor.AsNoTracking().ToListAsync();
        }
    }
}
