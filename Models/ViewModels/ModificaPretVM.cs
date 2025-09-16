using System.ComponentModel.DataAnnotations;
// using System.Collections.Generic;
// using Brutarie.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brutarie.Models.ViewModels
{
    [NotMapped]
    public class ModificaPretVM
    {
        [Required(ErrorMessage = "Vă rugăm selectați un produs.")]
        public int? ProdusId { get; set; }

        [Required(ErrorMessage = "Vă rugăm introduceți noul preț.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Prețul trebuie să fie mai mare ca zero.")]
        public decimal? PretNou { get; set; }

        // Proprietate pentru a popula dropdown-ul cu toate produsele
        public List<Produs> ToateProdusele { get; set; } = new List<Produs>();
    }
}
