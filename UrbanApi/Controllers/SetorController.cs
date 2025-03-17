using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using UrbanApi.DTOs.Setores;
using UrbanApi.Models;
using UrbanApi.Services.Setores;


namespace UrbanApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SetorController : ControllerBase
    {
        private readonly ISetorService _service;

        public SetorController(ISetorService service)
        {
            _service = service;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Obtém todos os setores", Description = "Retorna uma lista de setores cadastrados.")]
        [SwaggerResponse(200, "Lista de setores retornada com sucesso", typeof(IEnumerable<Setor>))]
        [Route("setores")]
        public async Task<IActionResult> ObterSetores()
        {
            return Ok(await _service.ObterTodosAsync());
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obtém um setor por ID", Description = "Retorna os dados de um setor específico pelo ID.")]
        [SwaggerResponse(200, "Setores encontrado", typeof(Usuario))]
        [SwaggerResponse(404, "Setor não encontrado")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var entity = await _service.ObterPorIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Cria um novo setor", Description = "Adiciona um novo setor ao sistema.")]
        [SwaggerResponse(201, "Setor criado com sucesso", typeof(Usuario))]
        [SwaggerResponse(400, "Dados inválidos")]
        public async Task<IActionResult> InserirSetor([FromBody] InInserirSetor dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = new Setor
            {
                Descricao = dto.Descricao,
                Nome = dto.Nome,
                ChefeId = dto.ChefeId,
                CategoriaId = dto.CategoriaId,
                DataHoraCriacao = DateTime.UtcNow
            };

            var novo = await _service.InserirAsync(entity);
            return CreatedAtAction(nameof(ObterPorId), new { id = novo?.Id }, novo);
        }

        [HttpPut]
        [SwaggerOperation(Summary = "Atualiza um setor", Description = "Modifica os dados de um setor existente.")]
        [SwaggerResponse(204, "Setor atualizado com sucesso")]
        [SwaggerResponse(400, "ID do setor inválido")]
        [SwaggerResponse(404, "Setor não encontrado")]
        [Route("alterar-usuario")]
        public async Task<IActionResult> AlterarSetor([FromBody] InAlterarSetor dto)
        {
            var atual = await _service.ObterPorIdAsync(dto.Id);
            if(atual == null) return NotFound("Setor não encontrado");

            atual.Nome = dto.Nome;
            atual.Descricao = dto.Descricao;
            atual.ChefeId = dto.ChefeId;
            atual.CategoriaId = dto.CategoriaId; 
            atual.UltimaAlteracao = DateTime.UtcNow;

            var atualizado = await _service.AlterarAsync(atual);
            if (!atualizado) return NotFound();

            return Ok(new { sucesso = atualizado });
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Deleta um setor", Description = "Remove um setor do sistema pelo ID.")]
        [SwaggerResponse(204, "Setor deletado com sucesso")]
        [SwaggerResponse(404, "Setor não encontrado")]
        public async Task<IActionResult> DeletarSetor(Guid id)
        {
            var deletado = await _service.DeletarAsync(id);
            if (!deletado) return NotFound();
            return Ok(new { sucesso = deletado });
        }


        [HttpPost("{id}/associar-chefe")]
        [SwaggerOperation(Summary = "Associa um chefe ao setor", Description = "Define um usuário como chefe do setor.")]
        [SwaggerResponse(200, "Chefe associado com sucesso")]
        [SwaggerResponse(400, "Dados inválidos")]
        [SwaggerResponse(404, "Setor ou usuário não encontrado")]
        public async Task<IActionResult> AssociarChefe(Guid id, [FromBody] InAssociarChefe dto)
        {
            var sucesso = await _service.AssociarChefeAsync(id, dto.ChefeId);
            if (!sucesso) return NotFound("Setor ou usuário não encontrado.");
            return Ok(new { sucesso });
        }

        [HttpPost("{id}/adicionar-usuarios")]
        [SwaggerOperation(Summary = "Adiciona usuários a um setor", Description = "Associa um ou mais usuários a um setor específico.")]
        [SwaggerResponse(200, "Usuários adicionados com sucesso")]
        [SwaggerResponse(400, "Dados inválidos")]
        [SwaggerResponse(404, "Setor ou usuários não encontrados")]
        public async Task<IActionResult> AdicionarUsuariosAoSetor(Guid id, [FromBody] InAdicionarUsuarios dto)
        {
            var sucesso = await _service.AdicionarUsuariosAoSetorAsync(id, dto.UsuariosIds);
            if (!sucesso) return NotFound("Setor ou usuários não encontrados.");
            return Ok(new { sucesso });
        }
    }
}
