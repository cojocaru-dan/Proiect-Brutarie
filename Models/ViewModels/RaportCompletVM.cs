namespace Brutarie.Models.ViewModels
{
    public class RaportCompletVM
    {
        public List<Produs> ProduseInStoc { get; set; }

        public List<Vanzare> Vanzari { get; set; }

        public decimal TotalIncasari { get; set; }
    }
}