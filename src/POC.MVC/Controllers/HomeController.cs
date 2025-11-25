using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using POC.MVC.Models;

namespace POC.MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(new TextViewModel());
        }


        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
