using Microsoft.AspNetCore.Mvc;

namespace ECS_Informatique.Controllers
{
    public class FormationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Catalogue()
        {
            return View();
        }
    }
}
