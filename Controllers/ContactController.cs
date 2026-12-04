using Microsoft.AspNetCore.Mvc;

namespace project_btvn.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
