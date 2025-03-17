using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UrbanApi.Utils;

namespace UrbanApi.Models
{
    public class Usuario
    {
        private DateTime dataHoraCriacao = DateTime.Now;

        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(150)]
        public string? Nome { get; set; } = "";

        [Required]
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

        public DateTime DataHoraCriacao { get => dataHoraCriacao; set => dataHoraCriacao = value; }
        public DateTime? UltimaAlteracao { get; set; }


        [ForeignKey("Setor")]
        public Guid? SetorId { get; set; }
        public Setor? Setor { get; set; }
    }
}
