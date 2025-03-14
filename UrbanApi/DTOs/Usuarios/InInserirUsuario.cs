using System.ComponentModel.DataAnnotations;
using UrbanApi.Utils;

namespace UrbanApi.DTOs.Usuarios
{
    public class InInserirUsuario
    {
        [Required(ErrorMessage = "Nome não informado")]
        [StringLength(150)]
        public string? Nome { get; set; } = "";

        [Required(ErrorMessage = "Senha não informada")]
        [StringLength(10)]
        public string? Senha { get; set; } = "";

        [Required]
        [StringLength(30)]
        public string? Email { get; set; } = "";

        [Required]
        [StringLength(12)]
        public string? Documento { get; set; } = "";

        [Required]
        public CargoEnum Cargo { get; set; } = CargoEnum.Municipe;
    }
}
