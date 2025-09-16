using System.ComponentModel.DataAnnotations;

namespace Brutarie.Models.ViewModels
{
    public class AlegeProdusVM
    {
        // Pastram categoria pentru a o pasa mai departe
        public string Categorie { get; set; }

        [Required(ErrorMessage = "Vă rugăm selectați un produs.")]
        public string ProdusSelectat { get; set; }

        // Lista de produse din care poate alege
        public List<string> ProduseDisponibile { get; set; } = new List<string>();
    }
}
