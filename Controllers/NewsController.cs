using Microsoft.AspNetCore.Mvc;
//Thư viện hồ trợ các đổi tượng SqlConnection, SqlCommand, SqlDataReader
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
//Nhân thấy cac Lop trong thư mục Attributes
using project_btvn.Areas.Admin.Attributes;
//Nhàn thấy cac lop trong thư mục Models
using project_btvn.Models;
//thư viện phân trang
using X.PagedList;
namespace project_btvn.Controllers
{
    public class NewsController : Controller
    {
        public MyDbContext db = new MyDbContext();
        public IActionResult Index()
        {
            var listNews = db.News.ToList(); // Lấy danh sách tin tức từ database
            return View(listNews); // Sẽ tìm file Views/News/Index.cshtml
        }
        public IActionResult Detail(int? id)
        {
            int _NewsId = id ?? 0;
            //Lẩy thông tin sản phẩn từ CSDL
            ItemNews news = db.News.Where(item => item.Id == _NewsId).FirstOrDefault();
            return View("Detail", news);
        }
    }
}
