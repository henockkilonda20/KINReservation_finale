using Microsoft.AspNetCore.Mvc;

namespace KINReservation.Web.Areas.Entreprise.Controllers
{
    [Area("Entreprise")]
    public class TableauDeBordController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
