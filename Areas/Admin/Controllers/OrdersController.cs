using Microsoft.AspNetCore.Mvc;
using project_btvn.Models; //nhin thay cac file .cs trong folder Models
using System.Data;//su dung DataTable
using X.PagedList; //phan trang
using project_btvn.Areas.Admin.Attributes;


namespace project_btvn.Areas.Admin.Controllers
{
    [Area("Admin")]
    //Kiem tra login
    [CheckLogin]
    public class OrdersController : Controller
    {
        public MyDbContext db = new MyDbContext();
        public IActionResult Index(int? page)
        {
            //lay trang  hien tai
            /*
             page ?? 1
                neu page khac null thi _CurrentPage = page
                neu page = null thi _CurrentPage = 1
             */
            int _CurrentPage = page ?? 1;
            //dinh nghia so ban ghi tren mot trang
            int _RecordPerPage = 20;
            //lay tat ca cac ban ghi trong table News
            List<ItemOrder> listRecord = db.Orders.OrderByDescending(item => item.Id).ToList();
            ViewBag.TotalOrders = db.Orders.Count();
            ViewBag.PendingOrders = db.Orders.Count(item => item.Status == 0);
            ViewBag.ProcessingOrders = db.Orders.Count(item => item.Status == 1);
            ViewBag.ShippingOrders = db.Orders.Count(item => item.Status == 2);
            ViewBag.CompletedOrders = db.Orders.Count(item => item.Status == 3);
            ViewBag.CancelledOrders = db.Orders.Count(item => item.Status == 4);
            //truyen gia tri ra view co phan trang
            //return Content(HttpContext.Session.GetString("id"));
            return View("Index", listRecord.ToPagedList(_CurrentPage, _RecordPerPage));
        }
        //chi tiet san pham
        public IActionResult Detail(int? id)
        {
            int _OrderId = id ?? 0;
            ViewBag.OrderId = _OrderId;
            //lay danh sach cac san pham thuoc don hang
            List<ItemOrderDetail> _ListRecord = db.OrdersDetail.Where(tbl => tbl.OrderId == _OrderId).ToList();
            return View("Detail", _ListRecord);
        }
        //giao hang
        public IActionResult Delivery(int? id)
        {
            return UpdateStatus(id, 1);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int? id, int status)
        {
            if (status < 0 || status > 3)
            {
                return BadRequest();
            }

            var order = db.Orders.FirstOrDefault(item => item.Id == (id ?? 0));
            if (order == null)
            {
                return NotFound();
            }

            order.Status = status;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
