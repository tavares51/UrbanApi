using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrbanApi.Models
{
    public class Setor
    {
        private DateTime dataHoraCriacao = DateTime.Now;

        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [ForeignKey("Chefe")]
        public Guid? ChefeId { get; set; }
        public Usuario? Chefe { get; set; }

        [Required]
        [StringLength(30)]
        public string? Nome { get; set; }

        [Required]
        [StringLength(256)]
        public string? Descricao { get; set;}

        public DateTime DataHoraCriacao { get => dataHoraCriacao; set => dataHoraCriacao = value; }
        public DateTime? UltimaAlteracao { get; set; }

        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();

        [ForeignKey("Categoria")]
        public Guid CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

    }
}
