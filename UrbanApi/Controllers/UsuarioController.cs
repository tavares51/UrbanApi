using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;
using System.Runtime.CompilerServices;
using UrbanApi.DTOs.Usuarios;
using UrbanApi.Models;
using UrbanApi.Services.Usuarios;

namespace UrbanApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Obtém todos os usuários", Description = "Retorna uma lista de usuários cadastrados.")]
        [SwaggerResponse(200, "Lista de usuários retornada com sucesso", typeof(IEnumerable<Usuario>))]
        [Route("usuarios")]
        public async Task<IActionResult> ObterUsuarios()
        {
            var usuarios = await _usuarioService.ObterUsuariosAsync();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obtém um usuário por ID", Description = "Retorna os dados de um usuário específico pelo ID.")]
        [SwaggerResponse(200, "Usuário encontrado", typeof(Usuario))]
        [SwaggerResponse(404, "Usuário não encontrado")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var usuario = await _usuarioService.ObterPorIdAsync(id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpGet("documento/{documento}")]
        [SwaggerOperation(Summary = "Obtém um usuário por documento", Description = "Retorna os dados de um usuário específico pelo documento.")]
        [SwaggerResponse(200, "Usuário encontrado", typeof(Usuario))]
        [SwaggerResponse(404, "Usuário não encontrado")]
        public async Task<IActionResult> ObterPorDocumento(string documento)
        {
            var usuario = await _usuarioService.ObterPorDocumentoAsync(documento);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Cria um novo usuário", Description = "Adiciona um novo usuário ao sistema.")]
        [SwaggerResponse(201, "Usuário criado com sucesso", typeof(Usuario))]
        [SwaggerResponse(400, "Dados inválidos")]
        public async Task<IActionResult> InserirUsuario([FromBody] InInserirUsuario dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuario = new Usuario
            {
                Nome = dto.Nome!,
                Documento = dto.Documento!,
                Email = dto.Email!,
                Senha = dto.Senha!, 
                Cargo = dto.Cargo
            };

            var novoUsuario = await _usuarioService.InserirUsuarioAsync(usuario);
            return CreatedAtAction(nameof(ObterPorId), new { id = novoUsuario?.Id }, novoUsuario);
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginUsuario([FromBody] UsuarioLogin dto)
        {
            var usuario = await _usuarioService.ValidarUsuarioAsync(email: dto.Email!, senha: dto.Senha!);
            if (usuario == null)
            {
                return Unauthorized("Credenciais inválidas");
            }
            return Ok(usuario);
        }


        [HttpPut]
        [SwaggerOperation(Summary = "Atualiza um usuário", Description = "Modifica os dados de um usuário existente.")]
        [SwaggerResponse(204, "Usuário atualizado com sucesso")]
        [SwaggerResponse(400, "ID do usuário inválido")]
        [SwaggerResponse(404, "Usuário não encontrado")]
        [Route("alterar-usuario")]
        public async Task<IActionResult> AlterarUsuario([FromBody] InAlterarUsuario usuarioDto)
        {
            if (usuarioDto.Id != usuarioDto.Id) return BadRequest("ID do usuário inválido.");

            var usuarioAtual = await _usuarioService.ObterPorIdAsync(usuarioDto.Id);
            if (usuarioAtual == null) return NotFound("Usuário não encontrado.");

            usuarioAtual.Nome = usuarioDto.Nome;
            usuarioAtual.Email = usuarioDto.Email;
            usuarioAtual.Documento = usuarioDto.Documento;
            usuarioAtual.Cargo = usuarioDto.Cargo;

            // Se a senha foi fornecida, atualiza-a (idealmente deve ser hashada antes de armazenar)
            if (!string.IsNullOrWhiteSpace(usuarioDto.Senha))
            {
                usuarioAtual.Senha = usuarioDto.Senha; // Substitua por um hash seguro (exemplo: BCrypt)
            }

            var atualizado = await _usuarioService.AlterarUsuarioAsync(usuarioAtual);
            if (!atualizado) return NotFound();

            return Ok(new { sucesso = atualizado });
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Deleta um usuário", Description = "Remove um usuário do sistema pelo ID.")]
        [SwaggerResponse(204, "Usuário deletado com sucesso")]
        [SwaggerResponse(404, "Usuário não encontrado")]
        public async Task<IActionResult> DeletarUsuario(Guid id)
        {
            var deletado = await _usuarioService.DeletarUsuarioAsync(id);
            if (!deletado) return NotFound();
            return Ok(new { sucesso = deletado });
        }
    }
}
