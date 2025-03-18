using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using UrbanApi.Utils;

namespace UrbanApi.Models
{
    public class HistoricoStatus
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid ChamadoId { get; set; }

        [ForeignKey("ChamadoId")]
        public Chamado? Chamado { get; set; }

        [Required]
        public StatusEnum Status { get; set; }

        [Required]
        public Guid UsuarioId { get; set; } // Usuário que alterou o status

        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }

        [Required]
        public DateTime DataAlteracao { get; set; } = DateTime.UtcNow;
    }
}
