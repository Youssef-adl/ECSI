using ECS_Informatique.Models;
using ECS_Informatique.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Configuration;
using System.Linq;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ECS_Informatique.Controllers
{
    public class AccueilController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly MemoryCache _cache;
        private readonly ILogger<AuthController> _logger;
        public AccueilController(ApplicationDbContext context, MemoryCache cache, ILogger<AuthController> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Contact contact)
        {
            // Message length validation
            if (contact.Message.Length > 5000)
            {
                return Json(new { success = false, errors = new List<string> { "Votre message dépasse 5000 mots." } });
            }

            //var ipAddress = GetClientIpAddress();
            var ipAddress = "172.108.10.271";

            // Check if IP is already blacklisted
            bool isBlacklisted = await _context.ListesNoire.AnyAsync(x => x.IpAddress == ipAddress);
            if (isBlacklisted)
            {
                return Json(new { success = false, errors = new List<string> { "Accès refusé." } });
            }

            // Rate limiting and flood detection
            var requestCountKey = $"request_count_{ipAddress}";
            var currentCount = _cache.Get<int>(requestCountKey) + 1;

            // Track requests for 1 minute
            _cache.Set(requestCountKey, currentCount, TimeSpan.FromMinutes(1));

            // If 5 or more attempts within 1 minute
            if (currentCount >= 10)
            {
                // Add to blacklist
                var blacklistEntry = new ListeNoire
                {
                    IpAddress = ipAddress,
                    Raison = "Trop de tentatives en moins d'une minute dans la formulaire de contact",
                    EmailTente = contact.Email,
                    NombreTentatives = currentCount,
                    DateBan = DateTime.UtcNow,
                    //DateExpirationBan = DateTime.UtcNow.AddYears(10), // Ban for 10 years
                    DateExpirationBan = DateTime.UtcNow.AddSeconds(30), // Ban for 30 seconds
                    TypeAttaque = "DDoS",
                    LocalisationMap = $"https://ip-api.com/{ipAddress}"
                };

                _context.ListesNoire.Add(blacklistEntry);
                await _context.SaveChangesAsync();

                // Also block in cache for immediate effect
                _cache.Set($"banned_{ipAddress}", true, TimeSpan.FromMinutes(1));

                _logger.LogWarning($"IP blacklisted for flooding: {ipAddress}");
                return Json(new { success = false, errors = new List<string> { "Trop de tentatives. Votre IP a été bloquée." } });
            }

            // Basic rate limiting (1 message per minute)
            if (_cache.TryGetValue(ipAddress, out _))
            {
                return Json(new { success = false, errors = new List<string> { "Vous ne pouvez envoyer qu'un message par minute." } });
            }

            // Set rate limit
            _cache.Set(ipAddress, DateTime.Now, TimeSpan.FromMinutes(1));

            if (ModelState.IsValid)
            {
                try
                {
                    contact.Date_message = DateTime.Now;
                    _context.Contacts.Add(contact);
                    await _context.SaveChangesAsync();

                    return Json(new { success = true, message = "Votre message est bien reçu!" });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error saving contact message");
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, errors = errors });
                }
            }

            return Json(new { success = false });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Newsletter(Newsletter newsletter)
        {
            //var ipAddress = GetClientIpAddress();
            var ipAddress = "172.108.10.271"; // For testing, remove in production

            // Check if IP is already blacklisted
            bool isBlacklisted = await _context.ListesNoire.AnyAsync(x => x.IpAddress == ipAddress);
            if (isBlacklisted)
            {
                return Json(new { success = false, errors = new List<string> { "Accès refusé." } });
            }

            // Rate limiting and flood detection
            var requestCountKey = $"newsletter_request_count_{ipAddress}";
            var currentCount = _cache.Get<int>(requestCountKey) + 1;

            // Track requests for 1 minute
            _cache.Set(requestCountKey, currentCount, TimeSpan.FromMinutes(1));

            // If 10 or more attempts within 1 minute (same threshold as contact form)
            if (currentCount >= 10)
            {
                // Add to blacklist
                var blacklistEntry = new ListeNoire
                {
                    IpAddress = ipAddress,
                    Raison = "Trop de tentatives en moins d'une minute dans le formulaire newsletter",
                    EmailTente = newsletter.Email,
                    NombreTentatives = currentCount,
                    DateBan = DateTime.UtcNow,
                    DateExpirationBan = DateTime.UtcNow.AddSeconds(30), // Ban for 30 seconds
                    TypeAttaque = "DDoS",
                    LocalisationMap = $"https://ip-api.com/{ipAddress}"
                };

                _context.ListesNoire.Add(blacklistEntry);
                await _context.SaveChangesAsync();

                // Also block in cache for immediate effect
                _cache.Set($"banned_{ipAddress}", true, TimeSpan.FromMinutes(1));

                _logger.LogWarning($"IP blacklisted for flooding newsletter: {ipAddress}");
                return Json(new { success = false, errors = new List<string> { "Trop de tentatives. Votre IP a été bloquée." } });
            }

            // Basic rate limiting (1 message per minute)
            if (_cache.TryGetValue($"newsletter_{ipAddress}", out _))
            {
                return Json(new { success = false, errors = new List<string> { "Vous ne pouvez envoyer qu'une inscription par minute." } });
            }

            // Set rate limit
            _cache.Set($"newsletter_{ipAddress}", DateTime.Now, TimeSpan.FromMinutes(1));

            if (ModelState.IsValid)
            {
                try
                {
                    newsletter.Date_message = DateTime.Now;
                    _context.Newsletters.Add(newsletter);
                    await _context.SaveChangesAsync();

                    return Json(new { success = true, message = "Votre inscription a été envoyée avec succès!" });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error saving newsletter subscription");
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    return Json(new { success = false, errors = errors });
                }
            }

            // If we got this far, something failed
            var modelErrors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return Json(new { success = false, errors = modelErrors });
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
            //var ipAddress = GetClientIpAddress();
            var ipAddress = "172.108.10.255";

            // Check if IP is already blacklisted
            bool isBlacklisted = await _context.ListesNoire.AnyAsync(x => x.IpAddress == ipAddress);
            if (isBlacklisted)
            {
                return Json(new { success = false, errors = new List<string> { "Accès refusé." } });
            }

            // Rate limiting and flood detection
            var requestCountKey = $"carriere_request_count_{ipAddress}";
            var currentCount = _cache.Get<int>(requestCountKey) + 1;
            _cache.Set(requestCountKey, currentCount, TimeSpan.FromMinutes(1));

            // File validation checks - must come before other checks
            if (demande.CV == null || demande.CV.Length == 0)
            {
                return Json(new { success = false, errors = new List<string> { "Veuillez téléverser un fichier CV." } });
            }

            // Check for JavaScript file upload attempts
            var fileExtension = Path.GetExtension(demande.CV.FileName).ToLowerInvariant();
            var isJsFile = fileExtension == ".js" || fileExtension == ".jscript" || fileExtension == ".javascript";

            if (isJsFile)
            {
                // Track JS file upload attempts
                var jsAttemptsKey = $"js_attempts_{ipAddress}";
                var jsAttemptsCount = _cache.Get<int>(jsAttemptsKey) + 1;
                _cache.Set(jsAttemptsKey, jsAttemptsCount, TimeSpan.FromHours(24)); // Track for 24 hours

                // If 3 or more JS upload attempts
                if (jsAttemptsCount >= 3)
                {
                    // Add to blacklist for XSS attempt
                    var blacklistEntry = new ListeNoire
                    {
                        IpAddress = ipAddress,
                        Raison = "Tentative répétée de téléversement de fichiers JavaScript dans le formulaire carriére",
                        EmailTente = demande.Email,
                        NombreTentatives = jsAttemptsCount,
                        DateBan = DateTime.UtcNow,
                        DateExpirationBan = DateTime.UtcNow.AddHours(24), // Ban for 24 hours
                        TypeAttaque = "Cross-Site Scripting (XSS)",
                        LocalisationMap = $"https://ip-api.com/{ipAddress}"
                    };

                    _context.ListesNoire.Add(blacklistEntry);
                    await _context.SaveChangesAsync();

                    _cache.Set($"banned_{ipAddress}", true, TimeSpan.FromHours(24));
                    _logger.LogWarning($"IP blacklisted for XSS attempts: {ipAddress}");

                    return Json(new
                    {
                        success = false,
                        errors = new List<string> {
                    "Tentative d'attaque XSS détectée. Votre IP a été bloquée."
                }
                    });
                }

                return Json(new
                {
                    success = false,
                    errors = new List<string> {
                "Les fichiers JavaScript ne sont pas autorisés.",
                $"Attention: Tentative {jsAttemptsCount}/3. Votre IP sera bloquée après 3 tentatives."
            }
                });
            }

            // Rest of your flood detection (10+ attempts in 1 minute)
            if (currentCount >= 10)
            {
                var blacklistEntry = new ListeNoire
                {
                    IpAddress = ipAddress,
                    Raison = "Trop de tentatives en moins d'une minute dans le formulaire carrière",
                    EmailTente = demande.Email,
                    NombreTentatives = currentCount,
                    DateBan = DateTime.UtcNow,
                    DateExpirationBan = DateTime.UtcNow.AddSeconds(30),
                    TypeAttaque = "DDoS",
                    LocalisationMap = $"https://ip-api.com/{ipAddress}"
                };

                _context.ListesNoire.Add(blacklistEntry);
                await _context.SaveChangesAsync();
                _cache.Set($"banned_{ipAddress}", true, TimeSpan.FromMinutes(1));
                _logger.LogWarning($"IP blacklisted for flooding carriere form: {ipAddress}");
                return Json(new { success = false, errors = new List<string> { "Trop de tentatives. Votre IP a été bloquée." } });
            }

            // Basic rate limiting (1 message per minute)
            if (_cache.TryGetValue($"carriere_{ipAddress}", out _))
            {
                return Json(new { success = false, errors = new List<string> { "Vous ne pouvez envoyer qu'une demande par minute." } });
            }

            // Check if the file is a PDF
            var allowedExtensions = new[] { ".pdf" };
            if (!allowedExtensions.Contains(fileExtension))
            {
                return Json(new { success = false, errors = new List<string> { "Seuls les fichiers PDF sont acceptés." } });
            }

            // Rest of your validations (Arabic chars, file size, message length)
            bool hasArabicChars = Regex.IsMatch(demande.CV.FileName, @"\p{IsArabic}");
            if (hasArabicChars)
            {
                return Json(new { success = false, errors = new List<string> { "Le nom du fichier ne doit pas contenir de caractères arabes." } });
            }

            const int maxFileSize = 10 * 1024 * 1024;
            if (demande.CV.Length > maxFileSize)
            {
                return Json(new { success = false, errors = new List<string> { "La taille du fichier ne doit pas dépasser 10 Mo." } });
            }

            if (demande.Message.Length > 5000)
            {
                return Json(new { success = false, errors = new List<string> { "Votre lettre de motivation est dépasser 5000 mots." } });
            }

            // Set rate limit
            _cache.Set($"carriere_{ipAddress}", DateTime.Now, TimeSpan.FromMinutes(1));

            // Process file upload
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

            demande.CVPath = Path.Combine("uploads", uniqueFileName);
            demande.Date_demande = DateTime.Now;

            if (!ModelState.IsValid)
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new { success = false, errors = errors });
            }

            try
            {
                _context.DemandesEmplois.Add(demande);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Votre demande a été envoyée avec succès!" });
            }
            catch (Exception ex)
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _logger.LogError(ex, "Error saving carriere application");
                return Json(new { success = false, errors = new List<string> { "Une erreur s'est produite lors de l'enregistrement de votre demande." } });
            }
        }

        public IActionResult DemandeLibre()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DemandeLibre(DemandeLibre demande)
        {
            //var ipAddress = GetClientIpAddress();
            var ipAddress = "172.108.10.255";

            // Check if IP is already blacklisted
            bool isBlacklisted = await _context.ListesNoire.AnyAsync(x => x.IpAddress == ipAddress);
            if (isBlacklisted)
            {
                return Json(new { success = false, errors = new List<string> { "Accès refusé." } });
            }

            // Rate limiting and flood detection
            var requestCountKey = $"demandelibre_request_count_{ipAddress}";
            var currentCount = _cache.Get<int>(requestCountKey) + 1;
            _cache.Set(requestCountKey, currentCount, TimeSpan.FromMinutes(1));

            // File validation checks - must come before other checks
            if (demande.CV == null || demande.CV.Length == 0)
            {
                return Json(new { success = false, errors = new List<string> { "Veuillez téléverser un fichier CV." } });
            }

            // Check for JavaScript file upload attempts
            var fileExtension = Path.GetExtension(demande.CV.FileName).ToLowerInvariant();
            var isJsFile = fileExtension == ".js" || fileExtension == ".jscript" || fileExtension == ".javascript";

            if (isJsFile)
            {
                // Track JS file upload attempts
                var jsAttemptsKey = $"js_attempts_{ipAddress}";
                var jsAttemptsCount = _cache.Get<int>(jsAttemptsKey) + 1;
                _cache.Set(jsAttemptsKey, jsAttemptsCount, TimeSpan.FromHours(24)); // Track for 24 hours

                // If 3 or more JS upload attempts
                if (jsAttemptsCount >= 3)
                {
                    // Add to blacklist for XSS attempt
                    var blacklistEntry = new ListeNoire
                    {
                        IpAddress = ipAddress,
                        Raison = "Tentative répétée de téléversement de fichiers JavaScript dans le formulaire demande libre",
                        EmailTente = demande.Email,
                        NombreTentatives = jsAttemptsCount,
                        DateBan = DateTime.UtcNow,
                        DateExpirationBan = DateTime.UtcNow.AddHours(24), // Ban for 24 hours
                        TypeAttaque = "Cross-Site Scripting (XSS)",
                        LocalisationMap = $"https://ip-api.com/{ipAddress}"
                    };

                    _context.ListesNoire.Add(blacklistEntry);
                    await _context.SaveChangesAsync();

                    _cache.Set($"banned_{ipAddress}", true, TimeSpan.FromHours(24));
                    _logger.LogWarning($"IP blacklisted for XSS attempts: {ipAddress}");

                    return Json(new
                    {
                        success = false,
                        errors = new List<string> {
                    "Tentative d'attaque XSS détectée. Votre IP a été bloquée."
                }
                    });
                }

                return Json(new
                {
                    success = false,
                    errors = new List<string> {
                "Les fichiers JavaScript ne sont pas autorisés.",
                $"Attention: Tentative {jsAttemptsCount}/3. Votre IP sera bloquée après 3 tentatives."
            }
                });
            }

            // Rest of your flood detection (10+ attempts in 1 minute)
            if (currentCount >= 10)
            {
                var blacklistEntry = new ListeNoire
                {
                    IpAddress = ipAddress,
                    Raison = "Trop de tentatives en moins d'une minute dans le formulaire demande libre",
                    EmailTente = demande.Email,
                    NombreTentatives = currentCount,
                    DateBan = DateTime.UtcNow,
                    DateExpirationBan = DateTime.UtcNow.AddSeconds(30),
                    TypeAttaque = "DDoS",
                    LocalisationMap = $"https://ip-api.com/{ipAddress}"
                };

                _context.ListesNoire.Add(blacklistEntry);
                await _context.SaveChangesAsync();
                _cache.Set($"banned_{ipAddress}", true, TimeSpan.FromMinutes(1));
                _logger.LogWarning($"IP blacklisted for flooding demande libre form: {ipAddress}");
                return Json(new { success = false, errors = new List<string> { "Trop de tentatives. Votre IP a été bloquée." } });
            }

            // Basic rate limiting (1 message per minute)
            if (_cache.TryGetValue($"demandelibre_{ipAddress}", out _))
            {
                return Json(new { success = false, errors = new List<string> { "Vous ne pouvez envoyer qu'une demande par minute." } });
            }

            // Check if the file is a PDF
            var allowedExtensions = new[] { ".pdf" };
            if (!allowedExtensions.Contains(fileExtension))
            {
                return Json(new { success = false, errors = new List<string> { "Seuls les fichiers PDF sont acceptés." } });
            }

            // Rest of your validations (Arabic chars, file size, message length)
            bool hasArabicChars = Regex.IsMatch(demande.CV.FileName, @"\p{IsArabic}");
            if (hasArabicChars)
            {
                return Json(new { success = false, errors = new List<string> { "Le nom du fichier ne doit pas contenir de caractères arabes." } });
            }

            const int maxFileSize = 10 * 1024 * 1024;
            if (demande.CV.Length > maxFileSize)
            {
                return Json(new { success = false, errors = new List<string> { "La taille du fichier ne doit pas dépasser 10 Mo." } });
            }

            if (demande.Message.Length > 5000)
            {
                return Json(new { success = false, errors = new List<string> { "Votre lettre de motivation est dépasser 5000 mots." } });
            }

            // Set rate limit
            _cache.Set($"demandelibre_{ipAddress}", DateTime.Now, TimeSpan.FromMinutes(1));

            // Process file upload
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

            demande.CVPath = Path.Combine("uploads", uniqueFileName);
            demande.Date_demande = DateTime.Now;

            if (!ModelState.IsValid)
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new { success = false, errors = errors });
            }

            try
            {
                _context.DemandesLibre.Add(demande);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Votre demande a été envoyée avec succès!" });
            }
            catch (Exception ex)
            {
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _logger.LogError(ex, "Error saving demande libre application");
                return Json(new { success = false, errors = new List<string> { "Une erreur s'est produite lors de l'enregistrement de votre demande." } });
            }
        }


        private string GetClientIpAddress()
        {
            // Check for forwarded headers first
            var forwardedHeader = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (!string.IsNullOrEmpty(forwardedHeader))
            {
                // The header can contain multiple IPs - the client's is first
                return forwardedHeader.Split(',')[0].Trim();
            }

            // Fall back to the connection remote IP
            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }



    }
}
