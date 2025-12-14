using Microsoft.AspNetCore.Mvc;

namespace KINReservation.Web.Controllers
{
    public class AccueilController : Controller
    {
        public IActionResult Index()
        {
            // Ceci sera la page d'accueil du site vitrine (Interface Client)
            return View();
        }

        public IActionResult Confidentialite()
        {
            return View();
        }
    }
}
