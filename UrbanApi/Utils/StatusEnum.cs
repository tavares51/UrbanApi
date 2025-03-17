using System.ComponentModel.DataAnnotations;

namespace UrbanApi.Utils
{
    public enum StatusEnum : ushort
    {
        [Display(Name = "Rascunho")]
        Rascunho,
        [Display(Name = "Pendente")]
        Pendente,
        [Display(Name = "Em Andamento")]
        EmAndamento,
        [Display(Name = "Resolvido")]
        Resolvido,
        [Display(Name = "Cancelado")]
        Cancelado
    }
}
