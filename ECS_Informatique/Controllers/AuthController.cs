using ECS_Informatique.Models;
using ECS_Informatique.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using System.Text.RegularExpressions;
using static ECS_Informatique.Controllers.AuthController;
using static ECS_Informatique.ViewModel.Login;
using System.Net.Http;
using System.Net;


namespace ECS_Informatique.Controllers
{
    public class AuthController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly MemoryCache _cache;
        private readonly ILogger<AuthController> _logger;
        public AuthController(ApplicationDbContext context, MemoryCache cache, ILogger<AuthController> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
            
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Login model)
        {
            //var ipAddress = GetClientIpAddress(); //Activer dans production
            var ipAddress = "196.75.109.99";
            var sqlInjectionCacheKey = $"sql_injection_{ipAddress}";
            var cacheKey = $"login_attempts_{ipAddress}";
            var firstAttemptKey = $"{cacheKey}_firstAttempt";
            var lastAttemptKey = $"{cacheKey}_lastAttempt";

            // Vérifier si l'IP est bannie définitivement
            if (_cache.Get<bool>($"banned_{ipAddress}"))
            {
                ModelState.AddModelError(string.Empty,
                "Votre adresse IP a été définitivement bloquée pour tentative répétée d'injection SQL. " +
                "Cette activité malveillante a été enregistrée.");
                return View(model);
            }

            // Détection d'injection SQL
            if (ContainsSqlInjection(model.Email) || ContainsSqlInjection(model.Password))
            {
                var injectionAttempts = _cache.Get<int>(sqlInjectionCacheKey) + 1;
                _cache.Set(sqlInjectionCacheKey, injectionAttempts, TimeSpan.FromDays(30)); // Conserver le compteur 30 jours

                if (injectionAttempts >= 3)
                {
                    // Bannir l'IP définitivement
                     //_cache.Set($"banned_{ipAddress}", true, TimeSpan.FromDays(365 * 10)); // 10 ans
                    _cache.Set($"banned_{ipAddress}", true, TimeSpan.FromSeconds(30)); // 30 second pour tester

                    // Enregistrer dans la liste noire
                    bool isAlreadyBlacklisted = await _context.ListesNoire.AnyAsync(x => x.IpAddress == ipAddress && x.TypeAttaque == "SQL Injection");
                    if (!isAlreadyBlacklisted)
                    {
                        var attaquant = new ListeNoire
                        {
                            IpAddress = ipAddress,
                            Raison = "Tentative répétée d'injection SQL",
                            EmailTente = model.Email,
                            NombreTentatives = injectionAttempts,
                            DateBan = DateTime.UtcNow,
                            DateExpirationBan = DateTime.UtcNow.AddYears(10),
                            TypeAttaque = "SQL Injection",
                            LocalisationMap = "https://ip-api.com/" + ipAddress + ""
                        };

                        _context.ListesNoire.Add(attaquant);
                        await _context.SaveChangesAsync();

                        _logger.LogWarning($"IP bannie définitivement: {ipAddress}");
                    }
                }

                ModelState.AddModelError(string.Empty, "Tentative malveillante détectée");
                return View(model);
            }

            // Vérifier si l'IP est bloquée
            if (_cache.TryGetValue(cacheKey, out int attemptCount) && attemptCount >= 5)
            {
                ModelState.AddModelError(string.Empty, "Trop de tentatives. Veuillez réessayer dans 24 heures.");

                // Enregistrer dans la liste noire
                bool isAlreadyBlacklisted = await _context.ListesNoire.AnyAsync(x => x.IpAddress == ipAddress);
                if (attemptCount == 5 && !isAlreadyBlacklisted)
                {
                    // Get timestamps from cache
                    DateTime firstAttempt = _cache.Get<DateTime>(firstAttemptKey);
                    DateTime lastAttempt = _cache.Get<DateTime>(lastAttemptKey);

                    // Calculate attack duration
                    TimeSpan attackDuration = lastAttempt - firstAttempt;

                    // Determine attack type (Hydra if all attempts within 10 seconds)
                    string attackType = (attackDuration.TotalSeconds <= 10) ? "Hydra" : "Brute Force";

                    var attaquant = new ListeNoire
                    {
                        IpAddress = ipAddress,
                        Raison = "Trop grand nombre de tentatives de mot de passe",
                        EmailTente = model.Email,
                        NombreTentatives = attemptCount,
                        DateBan = DateTime.UtcNow,
                        DateExpirationBan = DateTime.UtcNow.AddDays(1),
                        TypeAttaque = attackType,
                        LocalisationMap = "https://ip-api.com/" + ipAddress + ""
                    };

                    _context.ListesNoire.Add(attaquant);
                    await _context.SaveChangesAsync();
                }

                return View(model);
            }

            if (ModelState.IsValid)
            {
                var user = await _context.Personnelles.FirstOrDefaultAsync(u => u.Email == model.Email);

                if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
                {
                    // Incrémenter le compteur d'échecs
                    var newAttemptCount = (_cache.Get<int>(cacheKey)) + 1;

                    // Store first attempt time if this is the first attempt
                    if (newAttemptCount == 1)
                    {
                        _cache.Set(firstAttemptKey, DateTime.UtcNow, TimeSpan.FromSeconds(20));
                    }

                    // Always update last attempt time
                    _cache.Set(lastAttemptKey, DateTime.UtcNow, TimeSpan.FromSeconds(20));

                    // Update attempt count
                    _cache.Set(cacheKey, newAttemptCount, TimeSpan.FromSeconds(20)); // 30 seconds pour tester

                    ModelState.AddModelError(string.Empty, $"Email ou mot de passe incorrect. Tentatives restantes: {5 - newAttemptCount}");
                    return View(model);
                }

                if (user.IsActif != "oui")
                {
                    ModelState.AddModelError(string.Empty, "Votre compte est désactivé");
                    return View(model);
                }

                // Réinitialiser le compteur après une connexion réussie
                _cache.Remove(cacheKey);
                _cache.Remove(firstAttemptKey);
                _cache.Remove(lastAttemptKey);

                HttpContext.Session.SetString("Nom_complet", user.Nom_complet);
                HttpContext.Session.SetString("Role", user.Role);
                HttpContext.Session.SetInt32("Id_perso", user.Id_perso);

                if (user.Role == "Admin")
                {
                    return RedirectToAction("ListePerso", "Admin");
                }
            }

            return View(model);
        }

        private bool ContainsSqlInjection(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;

            // Patterns spécifiques plutôt que simples mots-clés
            var injectionPatterns = new[]
            {
        @"\b(SELECT|INSERT|UPDATE|DELETE|DROP|ALTER|CREATE|EXEC)\b.*\b(FROM|INTO|TABLE|DATABASE|WHERE|OR)\b",
        @"([';]).*?\1",  // Chaînes avec quotes et point-virgule
        @"--|\/\*",      // Commentaires SQL
        @"xp_cmdshell|sp_configure", // Commandes dangereuses
        @"\bWAITFOR\b\s+DELAY",      // Attaques temporelles
        @"\bUNION\b.*\bSELECT\b"     // Injections UNION
    };

            // Vérification des patterns en ignorant la casse
            return injectionPatterns.Any(pattern =>
                Regex.IsMatch(input, pattern, RegexOptions.IgnoreCase));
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


       
       



        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}
