using UrbanApi.Models;

namespace UrbanApi.Repositories.Usuarios
{
    public interface IUsuarioRepository
    {
        Task<bool> AlterarUsuarioAsync(Usuario usuario);
        Task<bool> DeletarUsuarioAsync(Guid id);
        Task<Usuario?> InserirUsuarioAsync(Usuario usuario);
        Task<Usuario?> ObterPorDocumentoAsync(string documento);
        Task<Usuario?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Usuario>> ObterUsuariosAsync();
        Task<IEnumerable<Usuario>> ObterUsuariosPorIdsAsync(IEnumerable<Guid> ids);
        Task<Usuario?> ValidarUsuarioAsync(string email, string senha);
    }
}
