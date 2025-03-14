using System.ComponentModel.DataAnnotations;

namespace UrbanApi.Utils
{
    public enum CargoEnum : ushort
    {
        [Display(Name = "Adiministrador")]
        Admin,
        [Display(Name = "Gerente")]
        Gerente,
        [Display(Name = "Funcionário")]
        Funcionario,
        [Display(Name = "Munícipe")]
        Municipe
    }
}
