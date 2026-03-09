using Microsoft.AspNetCore.Mvc;

namespace Eventify.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
