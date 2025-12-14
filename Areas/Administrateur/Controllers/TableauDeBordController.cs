using Microsoft.AspNetCore.Mvc;

namespace KINReservation.Web.Areas.Administrateur.Controllers
{
    [Area("Administrateur")]
    public class TableauDeBordController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
