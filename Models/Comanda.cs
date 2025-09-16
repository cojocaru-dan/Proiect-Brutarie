using System.ComponentModel.DataAnnotations;

namespace Brutarie.Models
{
    public class Comanda
    {
        public int Id { get; set; }

        [Required]
        public int ProdusId { get; set; }
        public Produs Produs { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Cantitatea trebuie să fie cel puțin 1")]
        public int Cantitate { get; set; }

        public string Status { get; set; } = "Nouă";
        public decimal PretLaComanda { get; set; }
    }
}

