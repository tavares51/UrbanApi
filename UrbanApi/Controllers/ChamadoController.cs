using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using UrbanApi.DTOs.Chamados;
using UrbanApi.Models;
using UrbanApi.Services.Chamados;
using UrbanApi.Utils;

namespace UrbanApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChamadoController(IChamadoService chamadoService) : ControllerBase
    {
        private readonly IChamadoService _chamadoService = chamadoService;

        [HttpGet]
        [SwaggerOperation(Summary = "Obtém todos os chamados", Description = "Retorna uma lista de chamados cadastrados.")]
        [SwaggerResponse(200, "Lista de chamados retornada com sucesso", typeof(IEnumerable<Chamado>))]
        [Route("chamados")]
        public async Task<IActionResult> ObterChamados()
        {
            var chamados = await _chamadoService.ObterTodosAsync();
            return Ok(chamados);
        }

        [HttpGet("chamados-usuario/{usuarioId}")]
        [SwaggerOperation(Summary = "Obtém todos os chamados por usuário", Description = "Retorna uma lista de chamados cadastrados do usuário.")]
        [SwaggerResponse(200, "Lista de chamados retornada com sucesso", typeof(IEnumerable<Chamado>))]
        [SwaggerResponse(404, "Chamados não encontrado")]
        public async Task<IActionResult> ObterPorUsuario(Guid usuarioId)
        {
            var chamados = await _chamadoService.ObterTodosPorUsuario(usuarioId);
            return chamados != null ? Ok(chamados) : NotFound();
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obtém um chamado por ID", Description = "Retorna os dados de um chamado específico pelo ID.")]
        [SwaggerResponse(200, "Chamado encontrado", typeof(Chamado))]
        [SwaggerResponse(404, "Chamado não encontrado")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var chamado = await _chamadoService.ObterPorIdAsync(id);
            if (chamado == null) return NotFound();
            return Ok(chamado);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Cria um novo chamado", Description = "Adiciona um novo chamado ao sistema.")]
        [SwaggerResponse(201, "Chamado criado com sucesso", typeof(InInserirChamado))]
        [SwaggerResponse(400, "Dados inválidos")]
        [HttpPost]
        public async Task<IActionResult> InserirChamado([FromBody] InInserirChamado dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ultimoChamado = await _chamadoService.ObterUltimoChamadoUsuario(dto.UsuarioId);
            int proximoNumero = 1;

            if (ultimoChamado != null && !string.IsNullOrWhiteSpace(ultimoChamado.CodigoRastreamento))
            {
                var numeroStr = new string([.. ultimoChamado.CodigoRastreamento.Where(char.IsDigit)]);
                if (int.TryParse(numeroStr, out var numero))
                    proximoNumero = numero + 1;
                else
                    return StatusCode(500, "Erro ao interpretar o último código de rastreamento.");
            }

            var chamado = new Chamado
            {
                Descricao = dto.Descricao,
                UsuarioId = dto.UsuarioId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Endereco = dto.Endereco,
                Status = dto.Status,
                Gravidade = dto.Gravidade,
                CodigoRastreamento = $"#{proximoNumero:D4}",
                CategoriaId = null
            };

            var novoChamado = await _chamadoService.InserirAsync(chamado);

            if (novoChamado == null)
                return StatusCode(500, "Erro ao salvar o chamado.");

            return CreatedAtAction(nameof(ObterPorId), new { id = novoChamado.Id }, novoChamado);
        }


        [HttpPut]
        [SwaggerOperation(Summary = "Atualiza um chamado", Description = "Modifica os dados de um chamado existente.")]
        [SwaggerResponse(204, "Chamado atualizado com sucesso")]
        [SwaggerResponse(400, "ID do chamado inválido")]
        [SwaggerResponse(404, "Chamado não encontrado")]
        public async Task<IActionResult> AlterarChamado([FromBody] InAlterarChamado dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var chamadoExistente = await _chamadoService.ObterPorIdAsync(dto.Id);
            if (chamadoExistente == null)
                return NotFound("Chamado não encontrado.");

            chamadoExistente.Descricao = dto.Descricao;
            chamadoExistente.Status = dto.Status;
            chamadoExistente.Gravidade = dto.Gravidade;
            chamadoExistente.UltimaAlteracao = DateTime.Now;

            await _chamadoService.AlterarAsync(chamadoExistente);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Exclui um chamado", Description = "Remove um chamado existente do sistema.")]
        [SwaggerResponse(204, "Chamado excluído com sucesso")]
        [SwaggerResponse(404, "Chamado não encontrado")]
        public async Task<IActionResult> DeletarChamado(Guid id)
        {
            var chamado = await _chamadoService.ObterPorIdAsync(id);
            if (chamado == null)
                return NotFound("Chamado não encontrado.");

            await _chamadoService.DeletarAsync(id);
            return NoContent();
        }

        [HttpPatch("{id}/alterar-status")]
        [SwaggerOperation(Summary = "Altera o status do chamado", Description = "Atualiza o status do chamado seguindo o fluxo permitido.")]
        [SwaggerResponse(204, "Status do chamado atualizado com sucesso")]
        [SwaggerResponse(400, "Transição de status inválida")]
        [SwaggerResponse(404, "Chamado não encontrado")]
        public async Task<IActionResult> AlterarStatus(Guid id, [FromBody] StatusEnum novoStatus)
        {
            var chamado = await _chamadoService.ObterPorIdAsync(id);
            if (chamado == null)
                return NotFound("Chamado não encontrado.");

            if (!ControleStatus.PodeAlterarStatus(chamado.Status, novoStatus))
                return BadRequest("Transição de status inválida.");

            chamado.Status = novoStatus;
            chamado.UltimaAlteracao = DateTime.Now;

            var atualizado = await _chamadoService.AlterarAsync(chamado);
            if (!atualizado) return NotFound();

            return Ok(new { sucesso = atualizado });
        }
    }
}
