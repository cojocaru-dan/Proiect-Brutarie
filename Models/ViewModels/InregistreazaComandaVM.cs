using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Brutarie.Models;

namespace Brutarie.Models.ViewModels
{
    public class InregistreazaComandaVM
    {
        [Required(ErrorMessage = "Vă rugăm selectați un produs.")]
        public int? ProdusId { get; set; }

        [Required(ErrorMessage = "Vă rugăm introduceți o cantitate.")]
        [Range(1, int.MaxValue, ErrorMessage = "Cantitatea trebuie să fie mai mare ca zero.")]
        public int? Cantitate { get; set; }

        // Lista pentru a popula dropdown-ul
        public List<Produs> ProduseFaraStoc { get; set; } = new List<Produs>();
    }
}
