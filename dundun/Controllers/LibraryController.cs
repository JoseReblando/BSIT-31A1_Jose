using Microsoft.AspNetCore.Mvc;

namespace dundun.Controllers
{
    public class LibraryController : Controller
    {
        public IActionResult Index()
        {

            return View();
        }
    }
}
