using Brutarie.Data;
using Brutarie.Models;
using Microsoft.AspNetCore.Mvc;
using Brutarie.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Brutarie.Controllers
{
    public class ProduseController : Controller
    {
        private readonly BrutarieDbContext _context;
        private readonly Dictionary<string, List<string>> _produsePredefinite = new Dictionary<string, List<string>>
        {
            { "Panificatie", new List<string> { "Paine", "Franzela", "Bagheta" } },
            { "Patiserie", new List<string> { "Pateu", "Merdenea", "Covrig", "Corn" } },
            { "Cofetarie", new List<string> { "Ecler", "Amandina", "Savarina", "Tort" } }
        };

        public ProduseController(BrutarieDbContext context)
        {
            _context = context;
        }

        // PAS 1: alegere categorie
        public IActionResult AlegeCategorie()
        {
            return View(new AlegeCategorieVM());
        }

        // PAS 1 - POST: Proceseaza categoria si redirectioneaza la pasul 2 alege produs
        [HttpPost]
        public IActionResult AlegeCategorie(AlegeCategorieVM model)
        {
            if (string.IsNullOrEmpty(model.Categorie))
            {
                return View(model);
            }
            return RedirectToAction("AlegeProdus", new { categorie = model.Categorie });
        }

        // PAS 2: Afiseaza formularul de alegere a produsului
        public IActionResult AlegeProdus(string categorie)
        {
            var model = new AlegeProdusVM
            {
                Categorie = categorie,
                ProduseDisponibile = ObtineNumeProdusePeCategorie(categorie)
            };
            return View(model);
        }

        // PAS 2 - POST: Proceseaza produsul si redirectioneaza la pasul 3 adauga cantitate pret
        [HttpPost]
        public IActionResult AlegeProdus(AlegeProdusVM model)
        {
            if (!ModelState.IsValid)
            {
                model.ProduseDisponibile = ObtineNumeProdusePeCategorie(model.Categorie);
                return View(model);
            }
            return RedirectToAction("AdaugaCantitatePret", new { categorie = model.Categorie, produs = model.ProdusSelectat });
        }

        // PAS 3: Afiseaza formularul final pentru cantitate si pret
        public IActionResult AdaugaCantitatePret(string categorie, string produs)
        {
            var produsExistent = _context.Produse
                .FirstOrDefault(p => p.Nume == produs && p.Categorie == categorie);

            var model = new AdaugaProdusVM
            {
                Categorie = categorie,
                Produs = produs,
                IsPretReadOnly = (produsExistent != null),
                Pret = produsExistent?.Pret ?? 0.01m
            };
            return View(model);
        }

        // PAS 3 - POST: Salveaza datele in baza de date
        [HttpPost]
        public IActionResult AdaugaCantitatePret(AdaugaProdusVM model)
        {
            if (!ModelState.IsValid)
            {
                return View("AdaugaCantitatePret", model);
            }

            var produsExistent = _context.Produse.FirstOrDefault(p => p.Nume == model.Produs && p.Categorie == model.Categorie);

            if (produsExistent == null)
            {
                CreeazaProdusNou(model);
            }
            else
            {
                ActualizeazaStocProdusExistent(produsExistent, model.Cantitate);
            }

            _context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        private void CreeazaProdusNou(AdaugaProdusVM model)
        {
            var produsNou = new Produs
            {
                Nume = model.Produs,
                Categorie = model.Categorie,
                Pret = model.Pret,
                Stoc = model.Cantitate
            };
            _context.Produse.Add(produsNou);
        }

        private void ActualizeazaStocProdusExistent(Produs produs, int stocDeAdaugat)
        {
            if (produs.Stoc == 0 && stocDeAdaugat > 0)
            {
                var rezultatOnorareComenzi = OnoreazaComenziInAsteptare(produs, stocDeAdaugat);

                stocDeAdaugat = rezultatOnorareComenzi.stocRamas;
                if (!string.IsNullOrEmpty(rezultatOnorareComenzi.mesajFinalNotificareComenzi))
                {
                    TempData["MesajFinalNotificareComenzi"] = rezultatOnorareComenzi.mesajFinalNotificareComenzi;
                }
            }
            produs.Stoc += stocDeAdaugat;
            _context.Produse.Update(produs);
        }

        private (int stocRamas, string mesajFinalNotificareComenzi) OnoreazaComenziInAsteptare(Produs produs, int stocDisponibil)
        {
            var comenziInAsteptare = _context.Comenzi
                .Where(c => c.ProdusId == produs.Id)
                .OrderBy(c => c.Id)
                .ToList();

            if (!comenziInAsteptare.Any())
            {
                return (stocDisponibil, string.Empty);
            }

            int comenziCompletOnorate = 0;
            int comenziPartialOnorate = 0;

            foreach (var comanda in comenziInAsteptare)
            {
                if (stocDisponibil <= 0) break;

                int cantitateDeOnorat = Math.Min(stocDisponibil, comanda.Cantitate);
                InregistreazaVanzare(produs, cantitateDeOnorat, comanda.PretLaComanda);
                stocDisponibil -= cantitateDeOnorat;
                comanda.Cantitate -= cantitateDeOnorat;

                if (comanda.Cantitate == 0)
                {
                    _context.Comenzi.Remove(comanda);
                    comenziCompletOnorate++;
                }
                else
                {
                    comanda.Status = "Parțial Onorată";
                    _context.Comenzi.Update(comanda);
                    comenziPartialOnorate++;
                }
            }

            var partiMesajNotificareComenzi = new List<string>();
            if (comenziCompletOnorate > 0)
            {
                partiMesajNotificareComenzi.Add($"{comenziCompletOnorate} comenzi complet onorate");
            }
            if (comenziPartialOnorate > 0)
            {
                partiMesajNotificareComenzi.Add($"{comenziPartialOnorate} comenzi parțial onorate");
            }

            if (partiMesajNotificareComenzi.Any())
            {
                string mesajNotificareComenzi = $"Pentru produsul '{produs.Nume}', au fost: {string.Join(" și ", partiMesajNotificareComenzi)}.";
                return (stocDisponibil, mesajNotificareComenzi);
            }

            return (stocDisponibil, string.Empty);
        }

        // functie auxiliara pentru lista de produse predefinite
        private List<string> ObtineNumeProdusePeCategorie(string categorie)
        {
            if (_produsePredefinite.ContainsKey(categorie))
            {
                return _produsePredefinite[categorie];
            }

            return new List<string>();
        }

        // GET: Produse/VindeProduse
        public IActionResult VindeProduse()
        {
            var model = new VindeProdusVM
            {
                // Populam lista doar cu produsele care au stoc mai mare ca zero
                ProduseDisponibile = _context.Produse.Where(p => p.Stoc > 0).ToList()
            };
            return View(model);
        }

        // POST: Produse/VindeProduse
        [HttpPost]
        public IActionResult VindeProduse(VindeProdusVM model)
        {
            model.ProduseDisponibile = _context.Produse.Where(p => p.Stoc > 0).ToList();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var produsDeVandut = _context.Produse.Find(model.ProdusId.Value);

            if (produsDeVandut == null)
            {
                ModelState.AddModelError("", "Produsul selectat nu este valid.");
                return View(model);
            }

            if (produsDeVandut.Stoc < model.Cantitate)
            {
                ModelState.AddModelError("Cantitate", "Stoc insuficient. Stoc disponibil: " + produsDeVandut.Stoc);
                return View(model);
            }

            ActualizeazaStocDupaVanzare(produsDeVandut, model.Cantitate);
            InregistreazaVanzare(produsDeVandut, model.Cantitate, produsDeVandut.Pret);

            _context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        private void ActualizeazaStocDupaVanzare(Produs produs, int cantitateVanduta)
        {
            produs.Stoc -= cantitateVanduta;
            _context.Produse.Update(produs);
        }
        private void InregistreazaVanzare(Produs produs, int cantitateVanduta, decimal pretDeVanzare)
        {
            var vanzare = new Vanzare
            {
                ProdusId = produs.Id,
                Cantitate = cantitateVanduta,
                PretLaVanzare = pretDeVanzare,
                Total = pretDeVanzare * cantitateVanduta
            };
            _context.Vanzari.Add(vanzare);
        }

        // GET: Afiseaza formularul de eliminare a produsului
        public IActionResult EliminaProdus()
        {
            var model = new EliminaProdusVM
            {
                // Trimitem la View doar produsele care au stoc
                ProduseDisponibile = _context.Produse.Where(p => p.Stoc > 0).ToList()
            };
            return View(model);
        }

        // POST: Proceseaza eliminarea produsului
        [HttpPost]
        public IActionResult EliminaProdus(EliminaProdusVM model)
        {
            // Verificam mai intai validarile de baza din ViewModel (campuri obligatorii, range)
            if (!ModelState.IsValid)
            {
                // Daca nu sunt valide, repopulam lista si reafisam formularul cu erori
                model.ProduseDisponibile = _context.Produse.Where(p => p.Stoc > 0).ToList();
                return View(model);
            }

            var produsSelectat = _context.Produse.Find(model.ProdusId.Value);

            if (produsSelectat.Stoc < model.CantitateDeEliminat)
            {
                ModelState.AddModelError(
                    "CantitateDeEliminat",
                    "Nu puteți elimina mai mult decât stocul existent. Stoc actual: " + produsSelectat.Stoc
                );

                // reafisam formularul
                model.ProduseDisponibile = _context.Produse.Where(p => p.Stoc > 0).ToList();
                return View(model);
            }

            // Daca toate validarile au trecut eliminam produsul
            produsSelectat.Stoc -= model.CantitateDeEliminat;
            _context.Produse.Update(produsSelectat);
            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        // GET: Afiseaza formularul de modificare a pretului
        public IActionResult ModificaPret()
        {
            var model = new ModificaPretVM
            {
                // Trimitem la View lista cu toate produsele existente
                ToateProdusele = _context.Produse.ToList()
            };
            return View(model);
        }

        // POST: Proceseaza modificarea pretului
        [HttpPost]
        public IActionResult ModificaPret(ModificaPretVM model)
        {
            if (!ModelState.IsValid)
            {
                model.ToateProdusele = _context.Produse.ToList();
                return View(model);
            }

            var produsDeActualizat = _context.Produse.Find(model.ProdusId.Value);

            if (produsDeActualizat == null)
            {
                ModelState.AddModelError("", "Produsul selectat nu mai există în baza de date.");
                model.ToateProdusele = _context.Produse.ToList();
                return View(model);
            }

            produsDeActualizat.Pret = model.PretNou.Value;
            _context.Produse.Update(produsDeActualizat);
            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}


