using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Diagnostics.HealthChecks;

//nhìn thấy các lớp trong thư mục Attribute
using project_btvn.Areas.Admin.Attributes;
//nhìn thấy các lớp trong thư mục Models
using project_btvn.Models;
//Thư viện phân trang
using X.PagedList;

namespace project_btvn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [CheckLogin]
    public class MenusController : Controller
    {
        public MyDbContext db = new MyDbContext();
        public IActionResult Index(int? page)
        {
            //Lấy danh sách người dùng từ csdl
            List<ItemMenu> menus = db.Menus.OrderByDescending(item => item.Id).ToList();
            //Phân trang
            int pageSize = 40;//Số lượng bản ghi trên mỗi trang
            int pageNumber = (page ?? 1);//Nếu page = null thì gán giá trị 1
            return View(menus.ToPagedList(pageNumber, pageSize));
        
        }
        // Get: Admin/Users/Update/Id
        public IActionResult Update(int id)
        {
            //Định nghĩa biến Action để phân biệt create và update
            ViewBag.FormAction = "/Admin/Menus/UpdatePost/" + id;
            //Lấy thông tin người dùng từ csdl thưo id
            ItemMenu menu = db.Menus.Where(item => item.Id == id).FirstOrDefault();
            //có thể sử dụng linq tường  inh để tư vấn
            //Item.User user  = (form item in db.Users where item Id == id select item).FirstOrDefaulr();

            return View("FormCreateUpdate", menu);
        }
        //POST: Admin/Users/Update/Id
        [HttpPost]
        public IActionResult UpdatePost(int id, ItemMenu menu   )
        {
            //Lấy thông tin người dùng từ csdl
            ItemMenu menuOld = db.Menus.Where(item => item.Id == id).FirstOrDefault();
            //cập nhật thông tin người dùng
            menuOld.Name = menu.Name;
            menuOld.Controller = menu.Controller;
            menuOld.Action = menu.Action;
            //Cập nhật dữ liệu vào db
            db.SaveChanges();
            return RedirectToAction("Index");
        
        }
        //DELETE: ADmin/Users/Delete/Id
        public IActionResult Delete(int id)
        {
            //dịnh dang
            ViewBag.Action="/Admin/Menus/Delete" + id;
            //lấy thông tin người dung ftuwf csdl theo id
            ItemMenu menu = db.Menus.Where(item => item.Id == id).FirstOrDefault();
            //xóa người dùng khỏi csdl
            db.Menus.Remove(menu);//xóa người dùng khỏi csdl
            db.SaveChanges();//Lưu thay đổi vào csdl
            return RedirectToAction("Index");
        }
        //GET: Admin/Users/Create
        public IActionResult Create()
        {
            //Định nghĩa biến action phân biệt giữa create và update
            ViewBag.FormAction = "/Admin/Menus/CreatePost";
            return View("FormCreateUpdate");
        }
        //POST: Admin/Users/CreatePost
        
        [HttpPost]
        public IActionResult CreatePost(ItemMenu newMenu)
        {
            //Lấy thông tin người dùng từ csdl
            ItemMenu menu = new ItemMenu();
            //cập nhật thông tin người dùng
            menu.Name = newMenu.Name;
            menu.Controller = newMenu.Controller;
            menu.Action = newMenu.Action;
            //thêm bản ghi
            db.Menus.Add(menu);
            //Cập nhật dữ liệu vào db
            db.SaveChanges();
            return RedirectToAction("Index");

        }
        //phân quyền
        //GET: Admin/Menus/Permission/Id
        public IActionResult Permission(int id)
        {
            ViewBag.MenuId = id;
            //Lấy thông tin người  dùng từ csdl 
            List<ItemUser> users = db.Users.OrderByDescending(item=> item.Id).ToList();
            return View(users);
        }
        //POST: Admin/Menus/PermissionPost/Id
        [HttpPost]
        public IActionResult PermissionPost(int id, int[] userIds)
        {
            //Xóa tất cả các bản ghi  trong bảng menuuser có trong menuId = id
            List<ItemMenuUser> menuUsers = db.MenuUser.Where(item => item.MenuId == id).ToList();
            //xóa các  bản ghi cũ trong bảng MenuUser 
            foreach(var menuUser in menuUsers)
            {
                db.MenuUser.Remove(menuUser);
            }
            db.SaveChanges();
            List<ItemUser> users =  db.Users.Where(item => userIds.Contains(item.Id)).ToList();
            //thêm các bản ghi mới vào bảng MenuUser
            foreach (var item in users)
            {
                if (!String.IsNullOrEmpty(Request.Form["user_" + item.Id]))
                {
                    ItemMenuUser menuUsser = new ItemMenuUser();
                    menuUsser.MenuId = id;
                    menuUsser.UserId = Convert.ToInt32(item.Id);
                    db.MenuUser.Add(menuUsser);
                }
            }
            db.SaveChanges();
            //Xử lý logic phân quyền ở đây
            return RedirectToAction("Index");
        }
    }
}
