using System.ComponentModel.DataAnnotations;
using UrbanApi.Utils;

namespace UrbanApi.DTOs.Chamados
{
    public class InAlterarChamado
    {
        public Guid Id { get; set; } 

        [StringLength(500)]
        public string? Descricao { get; set; }

        public StatusEnum Status { get; set; }

        public GravidadeEnum Gravidade { get; set; } 
    }
}
