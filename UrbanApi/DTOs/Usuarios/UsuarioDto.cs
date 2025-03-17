using System.ComponentModel.DataAnnotations;
using UrbanApi.Utils;

namespace UrbanApi.DTOs.Usuarios
{
    public class UsuarioDto
    {
        public Guid Id { get; set; }
        public string? Nome { get; set; }

        public string? Senha { get; set; }

        public string? Email { get; set; }

        public string? Documento { get; set; }

        public CargoEnum Cargo { get; set; }

        public string? SetorNome { get; set;}
        public Guid? SetorId { get; set; }
    }
}
