using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brutarie.Models.ViewModels
{
    [NotMapped]
    public class EliminaProdusVM
    {
        [Required(ErrorMessage = "Vă rugăm selectați un produs.")]
        public int? ProdusId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Cantitatea de eliminat trebuie să fie cel puțin 1.")]
        public int CantitateDeEliminat { get; set; }

        // Lista cu produsele care au stoc, pentru a popula dropdown-ul
        public List<Produs> ProduseDisponibile { get; set; } = new List<Produs>();
    }
}