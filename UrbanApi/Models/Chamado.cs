using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using UrbanApi.Utils;

namespace UrbanApi.Models
{
    public class Chamado
    {
        private DateTime dataHoraCriacao = DateTime.Now;

        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public string? CodigoRastreamento { get; set; } 

        [Required]
        [StringLength(500)]
        public string? Descricao { get; set; }

        [Required]
        public Guid UsuarioId { get; set; }
        public Usuario? Usuario { get; set;}

        public Guid? CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        public double Latitude { get; set; } 
        public double Longitude { get; set; }

        [StringLength(500)]
        public string? Endereco { get; set; }

        public StatusEnum Status { get; set; } = StatusEnum.Rascunho;

        public GravidadeEnum Gravidade { get; set; } = GravidadeEnum.Verde;

        public DateTime DataHoraCriacao { get => dataHoraCriacao; set => dataHoraCriacao = value; }
        public DateTime? UltimaAlteracao { get; set; }
    }
}
