using Microsoft.AspNetCore.Mvc;

namespace project_btvn.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
            //return Redirect("/Admin");
        }
    }
}
