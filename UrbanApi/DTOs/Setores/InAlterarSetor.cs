using System.ComponentModel.DataAnnotations;

namespace UrbanApi.DTOs.Setores
{
    public class InAlterarSetor
    {
        [Required]
        public Guid Id { get; set; }
        [Required]
        [StringLength(30)]
        public string? Nome { get; set; }

        [Required]
        [StringLength(256)]
        public string? Descricao { get; set; }

        public Guid? ChefeId { get; set; }

        public Guid CategoriaId { get; set; }
    }
}
