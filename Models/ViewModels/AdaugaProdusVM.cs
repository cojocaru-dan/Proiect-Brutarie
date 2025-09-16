using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Brutarie.Models.ViewModels
{
    [NotMapped]
    public class AdaugaProdusVM
    {
        // Pastram Categoria si Produsul pentru a sti ce salvam
        public string Categorie { get; set; }
        public string Produs { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Cantitatea trebuie să fie cel puțin 1.")]
        public int Cantitate { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Prețul trebuie să fie pozitiv")]
        public decimal Pret { get; set; }

        // Proprietatea care va controla dacă input-ul de pret este readonly
        public bool IsPretReadOnly { get; set; }
    }
}

