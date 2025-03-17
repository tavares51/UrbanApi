using UrbanApi.Models;
using UrbanApi.Repositories.Categorias;

namespace UrbanApi.Services.Cateogorias
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaService(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> AlterarAsync(Categoria categoria)
        {
            return await _repository.AlterarAsync(categoria);
        }

        public async Task<bool> DeletarAsync(Guid id)
        {
            return await _repository.DeletarAsync(id);
        }

        public async Task<Categoria?> InserirAsync(Categoria categoria)
        {
            return await _repository.InserirAsync(categoria);
        }

        public async Task<Categoria?> ObterPorIdAsync(Guid id)
        {
            return await _repository.ObterPorIdAsync(id);
        }

        public async Task<IEnumerable<Categoria>> ObterTodosAsync()
        {
            return await _repository.ObterTodosAsync();
        }
    }
}
