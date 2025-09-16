using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Brutarie.Models.ViewModels
{
    [NotMapped]
    public class VindeProdusVM
    {
        [Required(ErrorMessage = "Vă rugăm selectați un produs.")]
        public int? ProdusId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Cantitatea trebuie să fie de cel puțin 1.")]
        public int Cantitate { get; set; }

        public List<Produs> ProduseDisponibile { get; set; } = new List<Produs>();
    }
}
