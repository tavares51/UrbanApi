using System.ComponentModel.DataAnnotations;

namespace UrbanApi.DTOs.Setores
{
    public class SetorDto
    {
        public Guid Id { get; set; }
        public string? Nome { get; set; }

        public string? Descricao { get; set; }

        public Guid? ChefeId { get; set; }
        public string? CategoriaNome { get; set; }
    }
}
