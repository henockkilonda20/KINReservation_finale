using Microsoft.AspNetCore.Mvc;

namespace KINReservation.Web.Areas.Client.Controllers
{
    [Area("Client")]
    public class RechercheController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
