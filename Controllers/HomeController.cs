using Microsoft.AspNetCore.Mvc;

namespace ApiManager.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return Redirect("/swagger");
        }
    }
}
