using System.ComponentModel.DataAnnotations;
using UrbanApi.Models;
using UrbanApi.Utils;

namespace UrbanApi.DTOs.Chamados
{
    public class InInserirChamado
    {
        [Required(ErrorMessage = "Descrição não informada")]
        [StringLength(500)]
        public string? Descricao { get; set; }

        [Required(ErrorMessage = "Usuário não informado")]
        public Guid UsuarioId { get; set; }

        [Required(ErrorMessage = "Categoria não informada")]
        public Guid CategoriaId { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        [StringLength(500)]
        public string? Endereco { get; set; }

        public StatusEnum Status { get; set; } = StatusEnum.Rascunho;

        public GravidadeEnum Gravidade { get; set; } = GravidadeEnum.Verde;
    }
}
