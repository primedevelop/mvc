using Microsoft.AspNetCore.Mvc;

namespace MVC.Practice.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
