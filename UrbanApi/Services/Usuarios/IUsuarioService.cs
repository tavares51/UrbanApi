using UrbanApi.Models;

namespace UrbanApi.Services.Usuarios
{
    public interface IUsuarioService
    {
        Task<bool> AlterarUsuarioAsync(Usuario usuario);
        Task<bool> DeletarUsuarioAsync(Guid id);
        Task<Usuario?> InserirUsuarioAsync(Usuario usuario);
        Task<Usuario?> ObterPorDocumentoAsync(string documento);
        Task<Usuario?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Usuario>> ObterUsuariosAsync();
        Task<Usuario?> ValidarUsuarioAsync(string email, string senha);
    }
}
