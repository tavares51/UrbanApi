using UrbanApi.Models;
using UrbanApi.Repositories.Setores;
using UrbanApi.Repositories.Usuarios;

namespace UrbanApi.Services.Setores
{
    public class SetorService : ISetorService
    {
        private readonly ISetorRepository _repository;
        private readonly IUsuarioRepository _usuarioRepository;

        public SetorService(ISetorRepository repository, IUsuarioRepository usuarioRepository)
        {
            _repository = repository;
            _usuarioRepository = usuarioRepository;
        }
        public async Task<bool> AlterarAsync(Setor setor)
        {
            return await _repository.AlterarAsync(setor);
        }

        public async Task<bool> DeletarAsync(Guid id)
        {
            return await _repository.DeletarAsync(id);
        }

        public async Task<Setor?> InserirAsync(Setor setor)
        {
            return await _repository.InserirAsync(setor);
        }

        public async Task<Setor?> ObterPorIdAsync(Guid id)
        {
            return await _repository.ObterPorIdAsync(id);
        }

        public async Task<IEnumerable<Setor>> ObterTodosAsync()
        {
            return await _repository.ObterTodosAsync();
        }
        public async Task<bool> AssociarChefeAsync(Guid setorId, Guid chefeId)
        {
            var setor = await _repository.ObterPorIdAsync(setorId);
            var chefe = await _usuarioRepository.ObterPorIdAsync(chefeId);

            if (setor == null || chefe == null) return false;

            setor.ChefeId = chefeId;
            return await _repository.AlterarAsync(setor);
        }

        public async Task<bool> AdicionarUsuariosAoSetorAsync(Guid setorId, List<Guid> usuariosIds)
        {
            var setor = await _repository.ObterPorIdAsync(setorId);
            if (setor == null) return false;

            var usuarios = (await _usuarioRepository.ObterUsuariosPorIdsAsync(usuariosIds)).ToList();
            if (usuarios.Count != usuariosIds.Count) return false;

            foreach (var usuario in usuarios)
            {
                setor.Usuarios.Add(usuario); 
            }

            return await _repository.AlterarAsync(setor);
        }
    }
}
