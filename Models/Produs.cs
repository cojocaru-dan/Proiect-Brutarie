using System.ComponentModel.DataAnnotations;

namespace Brutarie.Models
{
    public class Produs
    {
        public int Id { get; set; }

        [Required]
        public string Nume { get; set; }

        [Required]
        public string Categorie { get; set; }  // Panificatie, Patiserie, Cofetarie

        [Range(0.01, double.MaxValue, ErrorMessage = "Prețul trebuie să fie mai mare ca 0")]
        public decimal Pret { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stocul nu poate fi negativ")]
        public int Stoc { get; set; }
    }
}

