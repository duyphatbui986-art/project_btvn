using Microsoft.AspNetCore.Mvc;
using project_btvn.Areas.Admin.Attributes;
namespace project_btvn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [CheckLogin]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
