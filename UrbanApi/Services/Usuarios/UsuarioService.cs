using UrbanApi.Models;
using UrbanApi.Repositories.Usuarios;

namespace UrbanApi.Services.Usuarios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }
        public async Task<bool> AlterarUsuarioAsync(Usuario usuario)
        {
            return await _usuarioRepository.AlterarUsuarioAsync(usuario);
        }

        public async Task<bool> DeletarUsuarioAsync(Guid id)
        {
            return await _usuarioRepository.DeletarUsuarioAsync(id);
        }

        public async Task<Usuario?> InserirUsuarioAsync(Usuario usuario)
        {
            return await _usuarioRepository.InserirUsuarioAsync(usuario);
        }

        public async Task<Usuario?> ObterPorDocumentoAsync(string documento)
        {
            return await _usuarioRepository.ObterPorDocumentoAsync(documento);
        }

        public async Task<Usuario?> ObterPorIdAsync(Guid id)
        {
            return await _usuarioRepository.ObterPorIdAsync(id);
        }

        public async Task<IEnumerable<Usuario>> ObterUsuariosAsync()
        {
            return await _usuarioRepository.ObterUsuariosAsync();
        }

        public async Task<Usuario?> ValidarUsuarioAsync(string email, string senha)
        {
            return await _usuarioRepository.ValidarUsuarioAsync(email, senha);
        }
    }
}
