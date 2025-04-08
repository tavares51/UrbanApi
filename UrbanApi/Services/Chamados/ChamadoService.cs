using Microsoft.EntityFrameworkCore;
using UrbanApi.Context;
using UrbanApi.Models;
using UrbanApi.Repositories.Chamados;

namespace UrbanApi.Services.Chamados
{
    public class ChamadoService : IChamadoService
    {
        private readonly IChamadoRepository _repository;
        public ChamadoService(IChamadoRepository repository) {
            _repository = repository;
        }
        public async Task<bool> AlterarAsync(Chamado chamado)
        {
            return await _repository.AlterarAsync(chamado);
        }

        public async Task<bool> DeletarAsync(Guid id)
        {
            return await _repository.DeletarAsync(id);
        }

        public async Task<Chamado?> InserirAsync(Chamado chamado)
        {
            return await _repository.InserirAsync(chamado);
        }

        public async Task<Chamado?> ObterPorIdAsync(Guid id)
        {
            return await _repository.ObterPorIdAsync(id);
        }

        public async Task<IEnumerable<Chamado>> ObterTodosAsync()
        {
            return await _repository.ObterTodosAsync();
        }

        public async Task<IEnumerable<Chamado>> ObterTodosPorUsuario(Guid userId)
        {
            return await _repository.ObterTodosPorUsuario(userId);
        }

        public async Task<Chamado?> ObterUltimoChamadoUsuario(Guid userId)
        {
            return await _repository.ObterUltimoChamadoUsuario(userId);
        }
    }
}
