using Microsoft.AspNetCore.Mvc;

namespace FurniApp.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
