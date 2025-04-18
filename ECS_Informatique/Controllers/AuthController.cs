using ECS_Informatique.Models;
using ECS_Informatique.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Text.RegularExpressions;
using static ECS_Informatique.ViewModel.Login;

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
        public async Task<IActionResult> Login(Login model)
        {

            //var ipAddress = GetClientIpAddress(); //Activer dans production
            var ipAddress = "172.31.99.181";
            var sqlInjectionCacheKey = $"sql_injection_{ipAddress}";
            var cacheKey = $"login_attempts_{ipAddress}";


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
                   // _cache.Set($"banned_{ipAddress}", true, TimeSpan.FromDays(365 * 10)); // 10 ans
                    _cache.Set($"banned_{ipAddress}", true, TimeSpan.FromSeconds(30)); // 30 second pour tester

                   

                    // Enregistrer dans la liste noire
                    var attaquant = new ListeNoire
                    {
                   
                        IpAddress = ipAddress,
                        Raison = "Tentative répétée d'injection SQL",
                        EmailTente = model.Email,
                        NombreTentatives = injectionAttempts,
                        DateBan = DateTime.UtcNow,
                        DateExpirationBan = DateTime.UtcNow.AddYears(10),
                        TypeAttaque = "SQL Injection",
                        LocalisationMap = "Soon..."
                    };

                    _context.ListesNoire.Add(attaquant);
                    await _context.SaveChangesAsync();

                    _logger.LogWarning($"IP bannie définitivement: {ipAddress}");
                }

                ModelState.AddModelError(string.Empty, "Tentative malveillante détectée");
                return View(model);
            }

            // Vérifier si l'IP est bloquée
            if (_cache.TryGetValue(cacheKey, out int attemptCount) && attemptCount >= 3)
            {
                ModelState.AddModelError(string.Empty, "Trop de tentatives. Veuillez réessayer dans 30 seconds.");
                return View(model);
            }

            if (ModelState.IsValid)
            {
                var user = await _context.Personnelles.FirstOrDefaultAsync(u => u.Email == model.Email);

                if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
                {
                    // Incrémenter le compteur d'échecs
                    var newAttemptCount = (_cache.Get<int>(cacheKey)) + 1;
                    _cache.Set(cacheKey, newAttemptCount, TimeSpan.FromSeconds(30)); // 30 seconds pour tester

                    ModelState.AddModelError(string.Empty, $"Email ou mot de passe incorrect. Tentatives restantes: {3 - newAttemptCount}");
                    return View(model);
                }

                if (user.IsActif != "oui")
                {
                    ModelState.AddModelError(string.Empty, "Votre compte est désactivé");
                    return View(model);
                }

                // Réinitialiser le compteur après une connexion réussie
                _cache.Remove(cacheKey);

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
