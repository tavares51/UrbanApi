using Microsoft.EntityFrameworkCore;
using UrbanApi.Context;
using UrbanApi.Models;

namespace UrbanApi.Repositories.Categorias
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;
        public CategoriaRepository(AppDbContext context) { 
            _context = context;
        }

        public async Task<bool> AlterarAsync(Categoria categoria)
        {
            _context.Categoria.Update(categoria);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeletarAsync(Guid id)
        {
            var entity = await ObterPorIdAsync(id);
            if (entity == null) return false;

            _context.Categoria.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Categoria?> InserirAsync(Categoria categoria)
        {
            await _context.Categoria.AddAsync(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<Categoria?> ObterPorIdAsync(Guid id)
        {
            return await _context.Categoria.FindAsync(id);
        }

        public async Task<IEnumerable<Categoria>> ObterTodosAsync()
        {
            return await _context.Categoria.AsNoTracking().ToListAsync();
        }
    }
}
