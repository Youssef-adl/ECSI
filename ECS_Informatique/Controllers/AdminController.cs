using ECS_Informatique.Models;
using ECS_Informatique.Repository.Services;
using ECS_Informatique.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace ECS_Informatique.Controllers
{
    [TypeFilter(typeof(AdminAuthorize))]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> ListePerso(string roleFilter, string statusFilter ="oui")
        {
            var id = HttpContext.Session.GetString("Id_perso");
            ViewBag.Id = id;

            var query = _context.Personnelles.AsQueryable();

           

            // Apply role filter if specified
            if (!string.IsNullOrEmpty(roleFilter))
            {
                query = query.Where(p => p.Role == roleFilter);
            }

            // Apply status filter if specified
            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(p => p.IsActif == statusFilter);
            }

            var personnelList = await query
                .OrderBy(p => p.Nom_complet)
                .ToListAsync();

            // Pass the current filter values to the view to maintain filter state
            ViewBag.RoleFilter = roleFilter;
            ViewBag.StatusFilter = statusFilter;

            return View(personnelList);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var personnel = await _context.Personnelles.FindAsync(id);
            if (personnel == null)
            {
                return NotFound();
            }

            personnel.IsActif = personnel.IsActif == "oui" ? "non" : "oui";
            await _context.SaveChangesAsync();

            // Redirect back to the list page which will show the updated status
            return RedirectToAction(nameof(ListePerso));
        }





        public IActionResult AjouterPerso()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterPerso(Personnelle perso)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    perso.Password = BCrypt.Net.BCrypt.HashPassword(perso.Password);
                    perso.IsActif = "oui";
                    _context.Personnelles.Add(perso);
                    await _context.SaveChangesAsync();

                    return Json(new { success = true, message = "Le membre a été ajouté avec succès!" });
                }
                catch (Exception ex)
                {
                    // Log the exception if needed
                    return Json(new { success = false, errors = new List<string> { "Une erreur s'est produite lors de l'ajout" } });
                }
            }

            // If we got this far, something failed
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Json(new { success = false, errors = errors });
        }



        public IActionResult ListeOffers(int? yearFilter, string statusFilter = "oui")
        {
            var offersQuery = _context.Offers.AsQueryable();

            // Apply filters
            if (yearFilter.HasValue)
            {
                offersQuery = offersQuery.Where(o => o.Date_Poste.Year == yearFilter.Value);
            }

            if (!string.IsNullOrEmpty(statusFilter))
            {
                offersQuery = offersQuery.Where(o => o.IsActive == statusFilter);
            }

            var viewModel = new OfferFilterViewModel
            {
                YearFilter = yearFilter,
                StatusFilter = statusFilter,
                Offers = offersQuery.ToList()
            };

            ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 5, 6)
                                    .OrderByDescending(y => y)
                                    .ToList();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatusoffer(int id)
        {
            var offer = _context.Offers.Find(id);
            if (offer == null)
            {
                return NotFound();
            }

            offer.IsActive = offer.IsActive == "oui" ? "non" : "oui";
            _context.SaveChanges();

            return RedirectToAction(nameof(ListeOffers));
        }

        public IActionResult AjouterOffer()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterOffer(Offer offer, List<string> Competencee)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        // Set offer properties
                        offer.IsActive = "oui";
                        offer.Date_Poste = DateTime.Now;

                        // Add the offer to context
                        _context.Offers.Add(offer);
                        await _context.SaveChangesAsync();

                        // Add competences if they exist
                        if (Competencee != null && Competencee.Any())
                        {
                            foreach (var competenceText in Competencee)
                            {
                                if (!string.IsNullOrWhiteSpace(competenceText))
                                {
                                    var competence = new Competence
                                    {
                                        Id_offer = offer.Id_offer,
                                        Competencee = competenceText.Trim()
                                    };
                                    _context.Competences.Add(competence);
                                }
                            }
                            await _context.SaveChangesAsync();
                        }

                        transaction.Commit();
                        return Json(new { success = true, message = "L'offre a été ajoutée avec succès!" });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        // Log the exception if needed
                        return Json(new { success = false, errors = new List<string> { "Une erreur s'est produite lors de l'ajout" } });
                    }
                }
            }

            // If we got this far, something failed
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Json(new { success = false, errors = errors });
        }


        public async Task<IActionResult> ListeDemandesOffers(int? offerId, string statutFilter = "Oui")
        {
            // Get all active offers for dropdown
            var activeOffers = await _context.Offers
                .OrderByDescending(o => o.Date_Poste)
                .Select(o => new {
                    o.Id_offer,
                    DisplayText = $"{o.Nom_poste} - {o.Date_Poste.Year}" // Format as "NomOffer - Year"
                })
                .ToListAsync();

            ViewBag.ActiveOffers = new SelectList(activeOffers, "Id_offer", "DisplayText", offerId);
            ViewBag.StatutFilter = statutFilter;

            // Start with base query
            var query = _context.DemandesEmplois
                .Include(d => d.Offer)
                .AsQueryable();

            // Apply offer filter if selected
            if (offerId.HasValue)
            {
                query = query.Where(d => d.Id_offer == offerId.Value);
            }

            // Filter by IsActive status
            query = query.Where(d => d.Offer.IsActive == statutFilter);

            // Order by submission date (newest first)
            query = query.OrderByDescending(d => d.Date_demande);

            var model = await query.ToListAsync();
            return View(model);
        }

        public IActionResult OpenCV(int id)
        {
            var demande = _context.DemandesEmplois.FirstOrDefault(d => d.Id_demandeOffer == id);

            if (demande == null || string.IsNullOrEmpty(demande.CVPath))
            {
                return NotFound();
            }

            // Normalize path separator and combine with web root
            var normalizedPath = demande.CVPath.Replace('\\', Path.DirectorySeparatorChar);
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, normalizedPath);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return File(fileStream, "application/pdf", Path.GetFileName(filePath));
        }

        public async Task<IActionResult> ListeDemandesLibre(int? yearFilter, string jobTypeFilter = "stage")
        {
            // Get distinct years from demands for dropdown
            var years = await _context.DemandesLibre
                .Select(d => d.Date_demande.Year)
                .Distinct()
                .OrderByDescending(y => y)
                .ToListAsync();

            ViewBag.Years = new SelectList(years, yearFilter);
            ViewBag.JobTypeFilter = jobTypeFilter;
            ViewBag.SelectedYear = yearFilter;

            // Start with base query
            var query = _context.DemandesLibre.AsQueryable();

            // Apply year filter if selected
            if (yearFilter.HasValue)
            {
                query = query.Where(d => d.Date_demande.Year == yearFilter.Value);
            }

           
            query = query.Where(d => d.JobType == jobTypeFilter)
                .OrderByDescending(d => d.Date_demande);

            var model = await query.ToListAsync();
            return View(model);
        }

        public IActionResult OpenCVLibre(int id)
        {
            var demande = _context.DemandesLibre.FirstOrDefault(d => d.Id_demandeLibre == id);

            if (demande == null || string.IsNullOrEmpty(demande.CVPath))
            {
                return NotFound();
            }

            // Normalize path separator and combine with web root
            var normalizedPath = demande.CVPath.Replace('\\', Path.DirectorySeparatorChar);
            var filePath = Path.Combine(_hostingEnvironment.WebRootPath, normalizedPath);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            return File(fileStream, "application/pdf", Path.GetFileName(filePath));
        }


        // GET: Admin/ListeContact
        public IActionResult ListeContact()
        {
            var contacts = _context.Contacts
                .OrderByDescending(c => c.Date_message)
                .ToList();

            return View(contacts);
        }

        // GET: Admin/ViewMessage/5
        public IActionResult ViewMessage(int id)
        {
            var contact = _context.Contacts.FirstOrDefault(c => c.Id_contact == id);
            if (contact == null)
            {
                return NotFound();
            }
            return PartialView("ViewMessage", contact); // Changed to match your view name
        }

        public IActionResult ListeNoire(string anneeFilter, string typeAttaqueFilter)
        {
            ViewBag.AnneeFilter = anneeFilter;
            ViewBag.TypeAttaqueFilter = typeAttaqueFilter;

            // Get all distinct attack types for the dropdown
            ViewBag.AllAttackTypes = _context.ListesNoire
                .Select(x => x.TypeAttaque)
                .Distinct()
                .ToList();

            ViewBag.AllYears = _context.ListesNoire
    .Select(x => x.DateBan.Year)
    .Distinct()
    .OrderByDescending(x => x)
    .ToList();

            var query = _context.ListesNoire.AsQueryable();

            // Apply filters if they exist
            if (!string.IsNullOrEmpty(anneeFilter))
            {
                query = query.Where(x => x.DateBan.Year.ToString() == anneeFilter);
            }

            if (!string.IsNullOrEmpty(typeAttaqueFilter))
            {
                query = query.Where(x => x.TypeAttaque == typeAttaqueFilter);
            }

            var model = query
    .OrderByDescending(x => x.DateBan)
    .ToList();

            return View(model);
        }

    }
}
