using ECS_Informatique.Models;
using ECS_Informatique.ViewModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Configuration;
using System.Linq;

namespace ECS_Informatique.Controllers
{
    public class AccueilController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AccueilController(ApplicationDbContext context)
        {
            _context = context;

        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Contact contact)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    contact.Date_message = DateTime.Now;
                    _context.Contacts.Add(contact);
                    await _context.SaveChangesAsync();

                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    // Log the exception if needed
                    return Json(new { success = false });
                }
            }

            // If we got this far, something failed
            return Json(new { success = false });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Newsletter(Newsletter newsletter)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    newsletter.Date_message = DateTime.Now;
                    _context.Newsletters.Add(newsletter);
                    await _context.SaveChangesAsync();

                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    // Log the exception if needed
                    return Json(new { success = false });
                }
            }

            // If we got this far, something failed
            return Json(new { success = false });
        }

        public IActionResult Carriere()
        {
            var activeOffers = _context.Offers
    .Where(o => o.IsActive.ToLower() == "oui")
    .Select(o => new OfferWithCompetences  // Map to your ViewModel
    {
        // Map all Offer properties
        Id_offer = o.Id_offer,
        Nom_poste = o.Nom_poste,
        Description = o.Description,
        Langue = o.Langue,
        TypeContrat = o.TypeContrat,
        ModeTravail = o.ModeTravail,
        Diplome = o.Diplome,
        Experience = o.Experience,
        // ... other properties ...

        // Manually load competences for this offer
        Competences = _context.Competences
            .Where(c => c.Id_offer == o.Id_offer)
            .ToList()
    })
    .ToList();

            return View(activeOffers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Carriere(DemandeEmploi demande)
        {
            // First handle the file upload
            if (demande.CV == null || demande.CV.Length == 0)
            {
                return Json(new { success = false, errors = new List<string> { "Veuillez téléverser un fichier CV." } });
            }

            // Process file upload first
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + demande.CV.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await demande.CV.CopyToAsync(fileStream);
            }

            // Now set the path before validation
            demande.CVPath = Path.Combine("uploads", uniqueFileName);
            demande.Date_demande = DateTime.Now;

            // Then validate the model
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new { success = false, errors = errors });
            }

            _context.DemandesEmplois.Add(demande);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Votre demande a été envoyée avec succès!" });
        }

        public IActionResult DemandeLibre()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DemandeLibre(DemandeLibre demande)
        {
            // First handle the file upload
            if (demande.CV == null || demande.CV.Length == 0)
            {
                return Json(new { success = false, errors = new List<string> { "Veuillez téléverser un fichier CV." } });
            }

            // Process file upload first
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + demande.CV.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await demande.CV.CopyToAsync(fileStream);
            }

            // Now set the path before validation
            demande.CVPath = Path.Combine("uploads", uniqueFileName);
            demande.Date_demande = DateTime.Now;

            // Then validate the model
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new { success = false, errors = errors });
            }

            _context.DemandesLibre.Add(demande);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Votre demande a été envoyée avec succès!" });
        }

       


       

    }
}
