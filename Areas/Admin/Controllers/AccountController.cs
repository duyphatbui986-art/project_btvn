using Microsoft.AspNetCore.Mvc;
using BC = BCrypt.Net;
using project_btvn.Models;
namespace project_btvn.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly MyDbContext _context = new MyDbContext();
        public IActionResult Login()
        {
            //GET : Admin/Account/Login
            return View();
            //return Content(BC.BCrypt.HashPassword("123"));
        }
        //POST : Admin/Account/Login
        [HttpPost]
        public IActionResult LoginPost(IFormCollection fc)
        {
            string _Email = fc["Email"].ToString().Trim();
            string _Password = fc["Password"].ToString().Trim();
            //Lấy thông tin user từ database theo email
            var user = _context.Users.Where(u => u.Email == _Email).FirstOrDefault();
            if (user == null)
            {
                TempData["Error"] = "Email không tồn tại";
                return RedirectToAction("Login");
            }
            else
            {
                //Kiểm tra mật khẩu
                if(BC.BCrypt.Verify(_Password, user.Password) == true)
                {
                    //Lưu thông tin đặng nhập vào session 
                    HttpContext.Session.SetString("IsLoggedIn", "true");
                    HttpContext.Session.SetString("Id", user.Id.ToString());
                    HttpContext.Session.SetString("Email", user.Email);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["Error"] = "Mật khẩu không đúng";
                    return RedirectToAction("Login");
                }
            }
        }
        //GET: Admin/Account/Logout
        public IActionResult Logout()
        {
            //xóa session
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
