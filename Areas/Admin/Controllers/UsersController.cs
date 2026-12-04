using Microsoft.AspNetCore.Mvc;
//Thư viện phân trang
using X.PagedList;
//Thư viện mã hóa chuỗi ký tự
using BC = BCrypt.Net.BCrypt;
//nhìn thấy các lớp trong thư mục Models
using project_btvn.Models;
//nhìn thấy các lớp trong thư mục Attribute
using project_btvn.Areas.Admin.Attributes;

namespace project_btvn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [CheckLogin]
    public class UsersController : Controller
    {
        private MyDbContext db = new MyDbContext();
        public IActionResult Index()
        {
            return RedirectToAction("Read");

        }
        public IActionResult Read(int? page)
        {
            //Lấy danh sách người dùng từ csdl
            List<ItemUser> users = db.Users.OrderByDescending(item=> item.Id).ToList();
            //Phân trang
            int pageSize = 4;//Số lượng bản ghi trên mỗi trang
            int pageNumber = (page ?? 1);//Nếu page = null thì gán giá trị 1
            return View(users.ToPagedList(pageNumber, pageSize));
        }
        // Get: Admin/Users/Update/Id
        public IActionResult Update(int id)
        {
            //Định nghĩa biến Action để phân biệt create và update
            ViewBag.Action = "/Admin/Users/UpdatePost/" + id;
            //Lấy thông tin người dùng từ csdl thưo id
            ItemUser user = db.Users.Where(item => item.Id == id).FirstOrDefault();
            //có thể sử dụng linq tường  inh để tư vấn
            //Item.User user  = (form item in db.Users where item Id == id select item).FirstOrDefaulr();

            return View("FormCreateUpdate",user);
        }
        //POST: Admin/Users/Update/Id
        [HttpPost]
        public IActionResult UpdatePost(int id, ItemUser user)
        {
            //Lấy thông tin người dùng từ csdl
            ItemUser userOld = db.Users.Where(item => item.Id == id).FirstOrDefault();
            //cập nhật thông tin người dùng
            userOld.Name = user.Name;
            userOld.Email = user.Email;
            //Nếu cập nhật mật khẩu mới thì mã hóa mẩ khẩu
            if(user.Password != null && user.Password != "")
            {
                userOld.Password = BC.HashPassword(user.Password);
            }
            //Cập nhật dữ liệu vào db
            db.SaveChanges();
            return RedirectToAction("Read");
        }
        //GET: Admin/Users/Create
        public IActionResult Create()
        {
            //Định nghĩa biến action phân biệt giữa create và update
            ViewBag.Action = "/Admin/Users/CreatePost";
            return View("FormCreateUpdate");
        }
        //POST: Admin/Users/CreatePost
        public IActionResult CreatePost(ItemUser user)
        {
            //Mã hóa mật khẩu
            user.Password = BC.HashPassword(user.Password);
            //Thêm người dùng vào csdl
            db.Users.Add(user);//thêm người dùng vào csdl
            db.SaveChanges();//Lưu thay đổi vào csdl
            return RedirectToAction("Read");
        }
        //DELETE: ADmin/Users/Delete/Id
        public IActionResult Delete(int id)
        {
            //lấy thông tin người dung ftuwf csdl theo id
            ItemUser user = db.Users.Where(item => item.Id == id).FirstOrDefault();
            //xóa người dùng khỏi csdl
            db.Users.Remove(user);//xóa người dùng khỏi csdl
            db.SaveChanges();//Lưu thay đổi vào csdl
            return RedirectToAction("Read");
        }
    }
}
