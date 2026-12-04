using Microsoft.AspNetCore.Mvc;
//Thư viện phân trang
using X.PagedList;

//nhìn thấy các lớp trong thư mục Models
using project_btvn.Models;
//nhìn thấy các lớp trong thư mục Attribute
using project_btvn.Areas.Admin.Attributes;
using Microsoft.AspNetCore.Mvc;
//thư viwwnj hỗ trợ các đối tượng  SqlCOnnenction, SqlCommand,SqlDataReader
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;


namespace project_btvn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [CheckLogin]
    public class NewsController : Controller
    {
        public MyDbContext db = new MyDbContext();
        
        //GET: Admin/News/Read
        public IActionResult Read(int? page)
        {   //Lấy danh sách người dùng từ CSDL
            List<ItemNews> News = db.News.OrderByDescending(item => item.Id).ToList();
            //Phân trang
            int pageSize = 4;//Số lượng bản ghi trên mỗi trang
            int pageNumber = (page ?? 1);//Nếu page = null thả gán giá trị 1
            return View(News.ToPagedList(pageNumber, pageSize));
        }
        //GET: Admin/News/Update/Id
        public IActionResult Update(int id)
        {
            //định nghĩa
            ViewBag.Action = "/Admin/News/UpdatePost/" + id;
            //lấy thông tin người dùng từ csdl theo id
            ItemNews product = db.News.Where(item => item.Id == id).FirstOrDefault();
            return View("FormCreateUpdate", product);
        }
        // POST: Admin/News/UpdatePost/Id
        [HttpPost]

        public IActionResult UpdatePost(int id, ItemNews product)
        {
            //Lấy thông tin người dung từ CSDL theo id
            ItemNews productOld = db.News.Where(item => item.Id == id).FirstOrDefault();
            //Cập nhật thông tin người dùng
            productOld.Name = product.Name;
            productOld.Description = product.Description;
            productOld.Content = product.Content;
      
            productOld.Hot = !String.IsNullOrEmpty(Request.Form["Hot"]) ? 1 : 0;
        
            if (Request.Form.Files.Count > 0)
            {
                var file = Request.Form.Files[0];
                //thêm chuôi tg
                string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;
                //Lấy tên ảnh cũ để xóa đi trước khi update ảnh mới
                string oldPhoto = productOld.Photo;
                //Lưu tên ảnh mới vào CSDL
                productOld.Photo = file.FileName;
                //Xóa ảnh cũ
                if (!string.IsNullOrEmpty(oldPhoto))
                {
                    string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Upload/News", oldPhoto);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }
                //Lưu ảnh mới vào thư mục wwwroot/upload/News
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Upload/News", fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                productOld.Photo = fileName;

            }

            db.SaveChanges();
            return RedirectToAction("Read");
        }
        //GET: Admin/News/Create/
        public IActionResult Create()
        {
            //định nghĩa
            ViewBag.Action = "/Admin/News/CreatePost";
            return View("FormCreateUpdate");
        }
        //POST
        [HttpPost]
        public IActionResult CreatePost(IFormCollection fc)
        {
            //
            //Lấy thông tin người dung từ CSDL theo id
            ItemNews product = new ItemNews();
            //Cập nhật thông tin người dùng
            product.Name = fc["Name"];
            product.Description = fc["Description"];
            product.Content = fc["Content"];
        
            product.Hot = !String.IsNullOrEmpty(Request.Form["Hot"]) ? 1 : 0;
            
        
            if (Request.Form.Files.Count > 0)
            {

                var file = Request.Form.Files[0];
                //Lấy tên ảnh cũ để xóa đi trước khi update ảnh mới
                string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;

                //Lưu ảnh mới vào thư mục wwwroot/upload/News
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Upload/News", fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                product.Photo = fileName;

            }
            db.News.Add(product);
            db.SaveChanges();
            return RedirectToAction("Read");
        }
        //delete
        public IActionResult Delete(int id)
        {
            ItemNews product = db.News.Where(Item => Item.Id == id).FirstOrDefault();
            //xóa ảnh cũ
            if (!string.IsNullOrEmpty(product.Photo))
            {
                string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Upload/News", product.Photo);
                if (System.IO.File.Exists(oldPath)) ;
                {
                    System.IO.File.Delete(oldPath);
                }

            }
            db.News.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Read");
        }


    }
}
