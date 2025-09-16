using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brutarie.Models.ViewModels
{
    [NotMapped]
    public class AlegeCategorieVM
    {
        [Required(ErrorMessage = "Vă rugăm selectați o categorie.")]
        public string Categorie { get; set; }
    }
}
