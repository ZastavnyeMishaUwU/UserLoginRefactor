using Microsoft.AspNetCore.Mvc;

namespace UserLoginRefactor.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}