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
    public class ProductsController : Controller
    {
        public MyDbContext db = new MyDbContext();
        public IActionResult Categories(int? page)
        {

            //Lấy dữ liệu từ csdl theo id
            List<ItemCategory> categories = db.Categories.OrderByDescending(item => item.CategoryId).Where(item => item.ParentId == 0).ToList();
            //phân trang
            int pageSize = 4;//Số lượng bản ghi trên mỗi trang
            int pageNumber = (page ?? 1);//Nếu page = null thì gán giá trị 1
            return View(categories.ToPagedList(pageNumber, pageSize));
            return View();
        }
        //GET: Admin/Products/Update/Id
        public IActionResult UpdateCategory(int id)
        {
            //đingj nghĩa action để phân biệt giữa create và update
            ViewBag.Action = "/Admin/Products/UpdateCategoryPost/" + id;
            //Lấy thông tin người dùng từ csdl theo id
            ItemCategory category = db.Categories.Where(item => item.CategoryId == id).FirstOrDefault();
            return View("FormCreateUpdateCategory", category);
        }
        //POST: Admin/Products/UpdateCategoryPost/Id
        public IActionResult UpdateCategoryPost(int id, ItemCategory category)
        {
            //Lấy thông tin người dùng từ csdl theo id
            ItemCategory categoryOld = db.Categories.Where(item => item.CategoryId == id).FirstOrDefault();
            //cập nhật thông tin 
            categoryOld.Name = category.Name;
            categoryOld.ParentId = category.ParentId;
            categoryOld.DisplayHomePage = !String.IsNullOrEmpty(Request.Form["DisplayHomePage"]) ? 1 : 0;
            //cập nhật dữ liệu vào csdl
            db.SaveChanges();
            return RedirectToAction("Categories");

        }
        //Get: Admin/Products/createCategory/id
        public IActionResult CreateCategory()
        {
            //Đing=hj nghĩa biến action phân biệt create và update
            ViewBag.Action = "/Admin/Products/CreateCategoryPost/";
            return View("FormCreateUpdateCategory");

        }
        // POST: Admin/Products/CreateCategoryPost/Id
        [HttpPost]
        public IActionResult CreateCategoryPost()
        {
            ItemCategory record = new ItemCategory();
            record.Name = Request.Form["Name"];
            record.ParentId = int.Parse(Request.Form["ParentId"]);
            record.DisplayHomePage = !String.IsNullOrEmpty(Request.Form["DisplayHomePage"]) ? 1 : 0;
            db.Categories.Add(record);
            db.SaveChanges();
            return RedirectToAction("Categories");
        }
        //Delete
        public IActionResult DeleteCategory(int id) {
            //Lấy thông tin từ csdl theo id
            ItemCategory category = db.Categories.Where(item => item.CategoryId == id).FirstOrDefault();
            db.Categories.Remove(category);
            db.SaveChanges();
            return RedirectToAction("Categories");

        }
        //GET: Admin/Products/Read
        public IActionResult Read(int? page)
        {   //Lấy danh sách người dùng từ CSDL
            List<ItemProduct> products = db.Products.OrderByDescending(item => item.Id).ToList();
            ViewBag.BestSellingProducts = (from detail in db.OrdersDetail
                                           join product in db.Products on detail.ProductId equals product.Id
                                           group detail by new { product.Id, product.Name } into sales
                                           orderby sales.Sum(item => item.Quantity) descending
                                           select new
                                           {
                                               ProductId = sales.Key.Id,
                                               ProductName = sales.Key.Name,
                                               Quantity = sales.Sum(item => item.Quantity)
                                           }).Take(5).ToList();
            //Phân trang
            int pageSize = 4;//Số lượng bản ghi trên mỗi trang
            int pageNumber = (page ?? 1);//Nếu page = null thả gán giá trị 1
            return View(products.ToPagedList(pageNumber, pageSize));
        }
        //GET: Admin/Products/Update/Id
        public IActionResult Update(int id)
        {
            //định nghĩa
            ViewBag.Action = "/Admin/Products/UpdatePost/" + id;
            //lấy thông tin người dùng từ csdl theo id
            ItemProduct product = db.Products.Where(item => item.Id == id).FirstOrDefault();
            return View("FormCreateUpdateProduct", product);
        }
        // POST: Admin/Products/UpdatePost/Id
        [HttpPost]

        public IActionResult UpdatePost(int id, ItemProduct product)
        {
            //Lấy thông tin người dung từ CSDL theo id
            ItemProduct productOld = db.Products.Where(item => item.Id == id).FirstOrDefault();
            //Cập nhật thông tin người dùng
            productOld.Name = product.Name;
            productOld.Description = product.Description;
            productOld.Content = product.Content;
            productOld.CategoryId = product.CategoryId;
            productOld.Hot = !String.IsNullOrEmpty(Request.Form["Hot"]) ? 1 : 0;
            productOld.Price = product.Price;
            productOld.Discount = product.Discount;
            productOld.Stock = product.Stock;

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
                    string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upload/products", oldPhoto);
                if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }
                //Lưu ảnh mới vào thư mục wwwroot/upload/products
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upload/products",fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                productOld.Photo = fileName;

            }

            db.SaveChanges();
            return RedirectToAction("Read");
        }
        //GET: Admin/Products/Create/
        public IActionResult Create()
        {
            //định nghĩa
            ViewBag.Action = "/Admin/Products/CreatePost";
            return View("FormCreateUpdateProduct");
        }
        //POST
        [HttpPost]
        public IActionResult CreatePost(IFormCollection fc)
        {
            //
            //Lấy thông tin người dung từ CSDL theo id
            ItemProduct product = new ItemProduct();
            //Cập nhật thông tin người dùng
            product.Name = fc["Name"];
            product.Description = fc["Description"];
            product.Content = fc["Content"];
            product.CategoryId = Convert.ToInt16(fc["CategoryId"]);
            product.Hot = !String.IsNullOrEmpty(Request.Form["Hot"]) ? 1 : 0;
            product.Price = Convert.ToDouble(fc["Price"]);
            product.Discount = Convert.ToDouble(fc["Discount"]);
            product.Stock = Convert.ToInt32(fc["Stock"]);
            if (Request.Form.Files.Count > 0)
            {

                var file = Request.Form.Files[0];
                //Lấy tên ảnh cũ để xóa đi trước khi update ảnh mới
                string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + file.FileName;

                //Lưu ảnh mới vào thư mục wwwroot/upload/products
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upload/products", fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }
                product.Photo = fileName;

            }
            db.Products.Add(product);
            db.SaveChanges();
            return RedirectToAction("Read");
        }
        //delete
        public IActionResult Delete(int id)
        {
            ItemProduct product = db.Products.Where(Item => Item.Id == id).FirstOrDefault();
            //xóa ảnh cũ
            if (!string.IsNullOrEmpty(product.Photo))
            {
                string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upload/products", product.Photo);
                if (System.IO.File.Exists(oldPath)) ;
                {
                    System.IO.File.Delete(oldPath);
                }

            }
            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Read");
        }
        
   
    } 
}
