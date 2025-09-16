using Brutarie.Models.ViewModels;
using Brutarie.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Brutarie.Controllers
{
    public class VanzariController : Controller
    {
        private readonly BrutarieDbContext _context;

        public VanzariController(BrutarieDbContext context)
        {
            _context = context;
        }

        // GET
        public IActionResult Index()
        {
            var vanzari = _context.Vanzari.Include(v => v.Produs).ToList();
            var produseInStoc = _context.Produse
                .OrderBy(p => p.Categorie)
                .ThenBy(p => p.Nume)   
                .ToList();

            var totalIncasari = vanzari.Sum(v => v.Total);

            var model = new RaportCompletVM
                {
                    Vanzari = vanzari,
                    ProduseInStoc = produseInStoc,
                    TotalIncasari = totalIncasari
                };

            return View(model);
        }
    }
}
