using Microsoft.AspNetCore.Mvc;

namespace ECS_Informatique.Controllers
{
    public class SocieteController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "À Propos — ECSI";
            return View();
        }

        public IActionResult MotDirecteur()
        {
            ViewData["Title"] = "Mot du Directeur — ECSI";
            return View();
        }

        public IActionResult Demarche()
        {
            ViewData["Title"] = "Notre Démarche — ECSI";
            return View();
        }

        public IActionResult Partenaires()
        {
            ViewData["Title"] = "Nos Partenaires — ECSI";
            return View();
        }

        public IActionResult Expertise()
        {
            ViewData["Title"] = "Expertise — ECSI";
            return View();
        }

        public IActionResult Service()
        {
            ViewData["Title"] = "Services — ECSI";
            return View();
        }

        public IActionResult Actualite()
        {
            ViewData["Title"] = "Actualités — ECSI";
            return View();
        }

        public IActionResult References()
        {
            ViewData["Title"] = "Nos Références — ECSI";
            return View();
        }
    }
}
