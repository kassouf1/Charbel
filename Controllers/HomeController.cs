using Microsoft.AspNetCore.Mvc;

namespace FurniApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
