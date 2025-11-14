using Microsoft.AspNetCore.Mvc;
using FurniApp.Models;
using System.Collections.Generic;

namespace FurniApp.Controllers
{
    public class AboutController : Controller
    {
   
        public IActionResult Index()
        {
          

            return View();
        }
    }
}
