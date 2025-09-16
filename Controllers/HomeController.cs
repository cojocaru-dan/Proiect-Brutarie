using Brutarie.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Brutarie.Controllers
{
    public class HomeController : Controller
    {
        private readonly BrutarieDbContext _context;

        public HomeController(BrutarieDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var produse = _context.Produse
                .OrderBy(p => p.Categorie)
                .ThenBy(p => p.Nume)
                .ToList();

            return View(produse);
        }

        public IActionResult Exit()
        {
            return View();
        }
    }
}
