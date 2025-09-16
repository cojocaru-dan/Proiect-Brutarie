using System.ComponentModel.DataAnnotations;

namespace Brutarie.Models
{
    public class Vanzare
    {
        public int Id { get; set; }

        [Required]
        public int ProdusId { get; set; }
        public Produs Produs { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Cantitatea trebuie să fie cel puțin 1")]
        public int Cantitate { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Totalul trebuie să fie pozitiv")]
        public decimal Total { get; set; }
        [Range(0.01, double.MaxValue)]
        public decimal PretLaVanzare { get; set; }
    }
}

