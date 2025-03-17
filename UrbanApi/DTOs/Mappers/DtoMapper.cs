using UrbanApi.DTOs.Setores;
using UrbanApi.DTOs.Usuarios;
using UrbanApi.Models;

namespace UrbanApi.DTOs.Mappers
{
    public static class DtoMapper
    {
        public static UsuarioDto ToDto(this Usuario usuario)
        {
            return new UsuarioDto
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Documento = usuario.Documento,
                SetorId = usuario.SetorId,
                SetorNome = usuario.Setor?.Nome
            };
        }

        public static SetorDto ToDto(this Setor setor)
        {
            return new SetorDto
            {
                Id = setor.Id,
                Nome = setor.Nome
            };
        }

    }
}
