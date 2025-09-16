using Brutarie.Data;
using Brutarie.Models;
using Brutarie.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Brutarie.Controllers
{
    public class ComenziController : Controller
    {
        private readonly BrutarieDbContext _context;

        public ComenziController(BrutarieDbContext context)
        {
            _context = context;
        }

        // GET: Comenzi
        public IActionResult Index()
        {
            var comenzi = _context.Comenzi.Include(c => c.Produs).ToList();
            return View(comenzi);
        }

        // GET: Comenzi/InregistreazaComanda
        public IActionResult InregistreazaComanda()
        {
            var model = new InregistreazaComandaVM
            {
                ProduseFaraStoc = _context.Produse.Where(p => p.Stoc == 0).ToList()
            };
            return View(model);
        }

        // POST: Comenzi/InregistreazaComanda
        [HttpPost]
        public IActionResult InregistreazaComanda(InregistreazaComandaVM model)
        {
            if (!ModelState.IsValid)
            {
                model.ProduseFaraStoc = _context.Produse.Where(p => p.Stoc == 0).ToList();
                return View(model);
            }

            var produsComandat = _context.Produse.Find(model.ProdusId.Value);
            if (produsComandat == null)
            {
                ModelState.AddModelError("", "Produsul selectat nu mai este valid.");
                model.ProduseFaraStoc = _context.Produse.Where(p => p.Stoc == 0).ToList();
                return View(model);
            }

            var comanda = new Comanda
            {
                ProdusId = model.ProdusId.Value,
                Cantitate = model.Cantitate.Value,
                Status = "Nouă",
                PretLaComanda = produsComandat.Pret
            };

            _context.Comenzi.Add(comanda);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
