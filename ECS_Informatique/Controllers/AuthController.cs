using ECS_Informatique.Models;
using ECS_Informatique.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static ECS_Informatique.ViewModel.Login;

namespace ECS_Informatique.Controllers
{
    public class AuthController : Controller
    {

        private readonly ApplicationDbContext _context;
        public AuthController(ApplicationDbContext context)
        {
            _context = context;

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
            if (ModelState.IsValid)
            {
                var user = await _context.Personnelles.FirstOrDefaultAsync(u => u.Email == model.Email);

                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect");
                    return View(model);
                }

                if (!BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
                {
                    ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect");
                    return View(model);
                }

                if (user.IsActif != "oui")
                {
                    ModelState.AddModelError(string.Empty, "Votre compte est désactivé");
                    return View(model);
                }

                HttpContext.Session.SetString("Nom_complet", user.Nom_complet);
                HttpContext.Session.SetString("Role", user.Role);
                HttpContext.Session.SetInt32("Id_perso", user.Id_perso);

                if (user.Role == "Admin")
                {
                    return RedirectToAction("ListePerso", "Admin");
                }

                // Add other role redirections here if needed
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}
