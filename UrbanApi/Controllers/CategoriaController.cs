using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using UrbanApi.DTOs.Categorias;
using UrbanApi.Models;
using UrbanApi.Services.Cateogorias;

namespace UrbanApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova categoria")]
        [SwaggerResponse(201, "Categoria criada com sucesso", typeof(Categoria))]
        [SwaggerResponse(400, "Erro na requisição")]
        public async Task<IActionResult> CriarCategoria([FromBody] InInserirCategoria categoriaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = new Categoria
            {
                Nome = categoriaDto.Nome!
            };

            var novo = await _categoriaService.InserirAsync(entity);
            return CreatedAtAction(nameof(ObterPorId), new { id = novo?.Id }, novo);
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Retorna todas as categorias")]
        [SwaggerResponse(200, "Lista de categorias retornada com sucesso", typeof(IEnumerable<InInserirCategoria>))]
        [Route("categorias")]
        public async Task<IActionResult> ObterCategorias()
        {
            var categorias = await _categoriaService.ObterTodosAsync();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obtém uma categoria pelo ID")]
        [SwaggerResponse(200, "Categoria encontrada", typeof(Categoria))]
        [SwaggerResponse(404, "Categoria não encontrada")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var categoria = await _categoriaService.ObterPorIdAsync(id);
            if (categoria == null) return NotFound();
            return Ok(categoria);
        }

        [HttpPut]
        [SwaggerOperation(Summary = "Atualiza uma categoria existente")]
        [SwaggerResponse(204, "Categoria atualizada com sucesso")]
        [SwaggerResponse(404, "Categoria não encontrada")]
        public async Task<IActionResult> AtualizarCategoria([FromBody] InAlterarCategoria categoriaDto)
        {
            var categoriaAtual = await _categoriaService.ObterPorIdAsync(categoriaDto.Id);
            if (categoriaAtual == null) return NotFound("Categoria não encontrada.");

            categoriaAtual.Nome = categoriaDto.Nome;

            var atualizado = await _categoriaService.AlterarAsync(categoriaAtual);

            if (!atualizado) return NotFound();
            return Ok(new { sucesso = atualizado });
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Exclui uma categoria")]
        [SwaggerResponse(204, "Categoria excluída com sucesso")]
        [SwaggerResponse(404, "Categoria não encontrada")]
        public async Task<IActionResult> ExcluirCategoria(Guid id)
        {
            var resultado = await _categoriaService.DeletarAsync(id);
            if (!resultado) return NotFound();
            return NoContent();
        }
    }
}
