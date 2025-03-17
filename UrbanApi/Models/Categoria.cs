using System.ComponentModel.DataAnnotations;

namespace UrbanApi.Models
{
    public class Categoria
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();


        [Required]
        [StringLength(30)]
        public string? Nome { get; set; }

        public Setor? Setor { get; set; }
    }
}
