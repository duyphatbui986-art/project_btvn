using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Newtonsoft.Json;
using project_btvn.Models;
namespace project_btvn.Controllers
{
    public class CartController : Controller
    {
        private readonly MyDbContext db = new MyDbContext();

        //thêm sản phảm vào giỏ hàng
        // 1. Dùng cho trường hợp bấm "Add to cart" ở trang danh sách sản phẩm (Truyền ID trực tiếp trên URL)
        [HttpGet]
        public IActionResult Add(int id)
        {
            // Mặc định thêm số lượng là 1 khi bấm từ trang danh sách
            Cart.CartAdd(HttpContext.Session, id, 1,"" ,"");
            var referer = Request.Headers.Referer.ToString();
            return !string.IsNullOrWhiteSpace(referer) ? Redirect(referer) : RedirectToAction("Read");
        }

        // 2. Dùng cho trường hợp bấm "Add to cart" ở trang chi tiết sản phẩm (Gửi dữ liệu qua Form POST kèm số lượng, màu, size)
        [HttpPost]
        public IActionResult Add(int id, int quantity = 1, string color = "", string size = "", bool buyNow = false)
        {
            // Thêm sản phẩm vào giỏ hàng chuẩn xác theo số lượng người dùng chọn
            Cart.CartAdd(HttpContext.Session, id, quantity, color, size);

            // (Tuỳ chọn) Nếu bạn muốn lưu thêm thông tin color và size vào item trong giỏ, có thể xử lý bổ sung tại đây.

            if (buyNow)
            {
                return RedirectToAction("Read");
            }

            var referer = Request.Headers.Referer.ToString();
            return !string.IsNullOrWhiteSpace(referer) ? Redirect(referer) : RedirectToAction("Read");
        }
        public IActionResult Read()
        {

            return View("Read");
        }

        [HttpGet]
        public IActionResult Orders()
        {
            if (!int.TryParse(HttpContext.Session.GetString("Customer_Id"), out var customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var orders = db.Orders
                .Where(order => order.CustomerId == customerId)
                .OrderByDescending(order => order.Create)
                .ToList();

            return View("Orders", orders);
        }

        [HttpGet]
        public IActionResult OrderDetails(int id)
        {
            if (!int.TryParse(HttpContext.Session.GetString("Customer_Id"), out var customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var order = db.Orders.FirstOrDefault(item => item.Id == id && item.CustomerId == customerId);
            if (order == null)
            {
                return NotFound();
            }

            var details = db.OrdersDetail
                .Where(detail => detail.OrderId == id)
                .Join(db.Products,
                    detail => detail.ProductId,
                    product => product.Id,
                    (detail, product) => new { Detail = detail, Product = product })
                .ToList();

            ViewBag.OrderDetails = details;
            return View("OrderDetails", order);
        }

        [HttpGet]
        public IActionResult Review(int id)
        {
            if (!int.TryParse(HttpContext.Session.GetString("Customer_Id"), out var customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var order = db.Orders.FirstOrDefault(item => item.Id == id && item.CustomerId == customerId && item.Status == 3);
            if (order == null)
            {
                return NotFound();
            }

            ViewBag.OrderDetails = db.OrdersDetail
                .Where(detail => detail.OrderId == id)
                .Join(db.Products, detail => detail.ProductId, product => product.Id, (detail, product) => new { Detail = detail, Product = product })
                .ToList();
            return View("Review", order);
        }
        //xóa sản phảm khởi giỏ hàng
        public IActionResult Remove(int id)
        {
            Cart.CartRemove(HttpContext.Session, id);//gọi hàm xóa sản phẩm khỏi giỏ hàng
            return RedirectToAction("Read");
        }
        //cập nhật số lượng sản phẩm trong giỏ hàng
        public IActionResult Update()
        {
            //Lấy chuỗi json
            string json_cart = HttpContext.Session.GetString("cart");
            //tạo biến cart để cb đo dữ liệu json vào
            List<Item> cart = new List<Item>();
            if(!String.IsNullOrEmpty(json_cart))
            {
                cart =JsonConvert.DeserializeObject<List<Item>>(json_cart);
            }
            foreach(var product in cart)
            {
                int quantity = Convert.ToInt32(Request.Form["product_" + product.ProductRecord.Id]);
                //goi ham update so luong
                Cart.CartUpdate(HttpContext.Session, product.ProductRecord.Id, quantity);
            }
          
            return RedirectToAction("Read");
        }
        public IActionResult Index()
        {
            return RedirectToAction("Read");
        }
        public IActionResult Destroy()
        {
            Cart.CartDestroy(HttpContext.Session);//goi ham CartDestroy de xoa toan bo san pham trong gio hang
            return RedirectToAction("Read");
        }
        //Thanh toan don hang

        // 1. Hiển thị trang quy trình đặt hàng & thanh toán (GET)
        [HttpGet]
        public IActionResult Checkout()
        {
            // Kiểm tra đăng nhập (nếu hệ thống quản lý khách hàng bằng Session "Customer_Id")
            string customerIdStr = HttpContext.Session.GetString("Customer_Id");
            if (string.IsNullOrEmpty(customerIdStr))
            {
                return RedirectToAction("Login", "Account");
            }

            List<Item> cart = Cart.GetCart(HttpContext.Session);
            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Read");
            }

            return View("Checkout", cart);
        }

        // 2. Xử lý khi khách hàng bấm nút "Xác nhận đặt hàng" (POST)
        // Action xử lý POST Checkout
        [HttpPost]
        public IActionResult Checkout(string shippingName, string shippingPhone, string shippingEmail, string shippingAddress, string note, string paymentMethod)
        {
            int customerId = Convert.ToInt32(HttpContext.Session.GetString("Customer_Id"));

            MyDbContext db = new MyDbContext();
            List<Item> _cart = Cart.GetCart(HttpContext.Session);
            if (_cart == null || _cart.Count == 0) return RedirectToAction("Read");

            foreach (var item in _cart)
            {
                var product = db.Products.FirstOrDefault(product => product.Id == item.ProductRecord.Id);
                if (product == null || product.Stock < item.Quantity)
                {
                    return BadRequest($"Sản phẩm {item.ProductRecord.Name} không đủ tồn kho.");
                }
            }

            // 1. Tạo bản ghi Order mới với thời gian thực (DateTime.Now)
            ItemOrder _RecordOrder = new ItemOrder();
            _RecordOrder.CustomerId = customerId;
            _RecordOrder.Create = DateTime.Now; // Thời gian thực lưu vào DB
            _RecordOrder.Price = _cart.Sum(tbl => (tbl.ProductRecord.Price - (tbl.ProductRecord.Price * tbl.ProductRecord.Discount) / 100) * tbl.Quantity);

            db.Orders.Add(_RecordOrder);
            db.SaveChanges(); // Lưu vào DB để sinh ra mã ID tự tăng (Ví dụ: ID = 6)

            int order_id = _RecordOrder.Id;

            // 2. Lưu chi tiết đơn hàng vào OrdersDetail
            foreach (var item in _cart)
            {
                if (item?.ProductRecord != null)
                {
                    ItemOrderDetail _RecordOrdersDetail = new ItemOrderDetail();
                    _RecordOrdersDetail.OrderId = order_id;
                    _RecordOrdersDetail.ProductId = item.ProductRecord.Id;
                    _RecordOrdersDetail.Price = item.ProductRecord.Price - (item.ProductRecord.Price * item.ProductRecord.Discount) / 100;
                    _RecordOrdersDetail.Quantity = item.Quantity;

                    var product = db.Products.First(product => product.Id == item.ProductRecord.Id);
                    product.Stock -= item.Quantity;

                    db.OrdersDetail.Add(_RecordOrdersDetail);
                }
            }
            db.SaveChanges();

            // Xóa giỏ hàng sau khi đặt thành công
            Cart.CartDestroy(HttpContext.Session);

            // Chuyển hướng sang trang thành công
            return RedirectToAction("OrderSuccess", new { id = order_id });
        }

        // Action hiển thị trang OrderSuccess
        public IActionResult OrderSuccess(int id)
        {
            MyDbContext db = new MyDbContext();
            var order = db.Orders.Find(id);

            // Lấy danh sách sản phẩm chi tiết thuộc đơn hàng này để hiển thị ra bảng sản phẩm đã mua
            // (Giả sử trong DbContext có bảng OrdersDetail liên kết với Products)
            var orderDetails = db.OrdersDetail
                                 .Where(d => d.OrderId == id)
                                 .Join(db.Products,
                                       detail => detail.ProductId,
                                       product => product.Id,
                                       (detail, product) => new { Detail = detail, Product = product })
                                 .ToList();

            // Truyền danh sách chi tiết này sang ViewBag để hiển thị trên View
            ViewBag.OrderDetails = orderDetails;

            return View("OrderSuccess", order);
        }
    }
}
    