using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project_btvn.Models;
using System;
using BC = BCrypt.Net;

namespace project_btvn.Controllers
{
    public class AccountController : Controller
    {
        public MyDbContext db = new MyDbContext();
        public IActionResult Register()
        {
            //Tạo biến action để lưu thông tin action hiẹn tại 
            ViewBag.Action = "/Account/RegisterPost";
            return View();
        }
        //Post
        [HttpPost]
        public IActionResult RegisterPost(IFormCollection fc)
        {
            string _Email = fc["Email"].ToString().Trim(); //.Trim() để loai bo khoang trang ở dau va cuoi chuoi
            string _Password = fc["Password"].ToString().Trim();
            string _Name = fc["Name"].ToString().Trim();
            string _Address = fc["Address"].ToString().Trim();
            string _Phone = fc["Phone"].ToString().Trim();
            //Lay thông tin user từ database theo email
            var customer = new ItemCustomer();
            customer.Email = _Email;
            customer.Password = BC.BCrypt.HashPassword(_Password);
            customer.Name = _Name;
            customer.Address = _Address;
            customer.Phone = _Phone;
            var _context = new MyDbContext();//Khởi tạo đối tượng MyDbContext để truy cập csdl
            _context.Customers.Add(customer);//thê khách hàng vào csdl
            _context.SaveChanges();//lưu thây đổi và csdl
            TempData["success"] = "Đăng ký thành công";//hiển thị thông báo đăng ký thành công
            return RedirectToAction("Login");

            
        }
        //Get login
        public IActionResult Login()
        {
            ViewBag.Action = "/Account/LoginPost";
            return View();
        }
        //Post
        [HttpPost]
        public IActionResult LoginPost(IFormCollection fc)
        {
            string _Email = fc["Email"].ToString().Trim(); //.Trim() để loại bò khoảng trắng ở dầu và cuối chuoi
            string _Password = fc["Password"].ToString().Trim();
            //Lẩy thong tin user tử database theo email
            var customer = db.Customers.Where(u => u.Email == _Email).FirstOrDefault();
            if (customer == null)
            {
                TempData ["error"] = "Email không tồn tại";
                return RedirectToAction("Login");
            }
            else
            {
                //kiển tra nặt khẩu
                if (BC.BCrypt.Verify(_Password, customer.Password) == true)
                {
                    //Lưu thông tin đăng nhập vào session
                    HttpContext.Session.SetString("Customer_IsLoggedIn", "true");
                    HttpContext.Session.SetString("Customer_Id", customer.Id.ToString());
                    HttpContext.Session.SetString("Customer_Email", customer.Email);
                    HttpContext.Session.SetString("Customer_Name", customer.Name ?? customer.Email);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["error"] = "Mặt khẩu không dúng";
                    return RedirectToAction("Login");

                }  
            }
        }
        //Get: Account/Logout
        public IActionResult Logout()
        {
            //xóa session
            HttpContext.Session.Clear();//xóa tất cả session
            return RedirectToAction("Login");

            
        }
    }
}
