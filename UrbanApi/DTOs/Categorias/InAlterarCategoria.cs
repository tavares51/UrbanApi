using System.ComponentModel.DataAnnotations;

namespace UrbanApi.DTOs.Categorias
{
    public class InAlterarCategoria
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        public string? Nome { get; set; }
    }
}
