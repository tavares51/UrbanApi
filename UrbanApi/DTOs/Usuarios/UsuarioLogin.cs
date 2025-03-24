using System.ComponentModel.DataAnnotations;

namespace UrbanApi.DTOs.Usuarios
{
    public class UsuarioLogin
    {
        [Required]
        public String? Email { get; set; }
        [Required]
        public String? Senha { get; set; }
    }
}
