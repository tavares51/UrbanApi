using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using UrbanApi.Context;
using UrbanApi.Models;

namespace UrbanApi.Repositories.Usuarios
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AlterarUsuarioAsync(Usuario usuario)
        {
            _context.Usuario.Update(usuario);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeletarUsuarioAsync(Guid id)
        {
            var usuario = await ObterPorIdAsync(id);
            if (usuario == null) return false;

            _context.Usuario.Remove(usuario);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Usuario?> InserirUsuarioAsync(Usuario usuario)
        {
            await _context.Usuario.AddAsync(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }

        public async Task<Usuario?> ObterPorDocumentoAsync(string documento)
        {
            return await _context.Usuario.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Documento == documento);
        }

        public async Task<Usuario?> ObterPorIdAsync(Guid id)
        {
            return await _context.Usuario.FindAsync(id);
        }

        public async Task<IEnumerable<Usuario>> ObterUsuariosAsync()
        {
            return await _context.Usuario.AsNoTracking().ToListAsync();
        }

        public async Task<IEnumerable<Usuario>> ObterUsuariosPorIdsAsync(IEnumerable<Guid> ids)
        {
            return await _context.Usuario
                .Where(u => ids.Contains(u.Id))
                .ToListAsync();
        }

        public async Task<Usuario?> ValidarUsuarioAsync(string email, string senha)
        {
            return await _context.Usuario.Where(u => u.Email == email && u.Senha == senha).FirstOrDefaultAsync();
        }
    }
}
