using System.ComponentModel.DataAnnotations;

namespace UrbanApi.DTOs.Categorias
{
    public class InInserirCategoria
    {
        [Required]
        public string? Nome { get; set; }
    }
}
