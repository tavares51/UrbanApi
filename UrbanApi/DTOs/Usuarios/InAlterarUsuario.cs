using System.ComponentModel.DataAnnotations;
using UrbanApi.Utils;

namespace UrbanApi.DTOs.Usuarios
{
    public class InAlterarUsuario
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string? Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(10, MinimumLength = 6, ErrorMessage = "A senha deve ter entre 6 e 10 caracteres.")]
        public string? Senha { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [Required]
        [StringLength(12)]
        public string? Documento { get; set; }

        public CargoEnum Cargo { get; set; }
    }
}
