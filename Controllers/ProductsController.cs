using Microsoft.AspNetCore.Mvc;
//Thư viện phân trang
using X.PagedList;

//nhìn thấy các lớp trong thư mục Models
using project_btvn.Models;
//nhìn thấy các lớp trong thư mục Attribute
using project_btvn.Areas.Admin.Attributes;

//thư viwwnj hỗ trợ các đối tượng  SqlCOnnenction, SqlCommand,SqlDataReader
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace project_btvn.Controllers
{
    public class ProductsController : Controller
    {
        public MyDbContext db = new MyDbContext();
        public IActionResult Index(int? page, int[]? categoryIds, string[]? priceRanges, string? q)
        {
            int pageSize = 12; // Số sản phẩm trên 1 trang tùy bạn chọn
            int pageNumber = (page ?? 1);

            var productsQuery = db.Products.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                productsQuery = productsQuery.Where(product => product.Name.Contains(q));
            }
            if (categoryIds != null && categoryIds.Any(categoryId => categoryId > 0))
            {
                productsQuery = productsQuery.Where(product => categoryIds.Contains(product.CategoryId));
            }
            productsQuery = ApplyPriceFilter(productsQuery, priceRanges);
            ViewBag.SelectedCategoryIds = categoryIds ?? Array.Empty<int>();
            ViewBag.SelectedPriceRanges = priceRanges ?? Array.Empty<string>();
            ViewBag.SearchTerm = q;

            var allProducts = productsQuery.OrderByDescending(m => m.Id).ToPagedList(pageNumber, pageSize);
            // Truyền danh sách này sang file View (Index.cshtml hoặc Category.cshtml)
            return View("Category",allProducts);
        }
        public IActionResult Category(int? id, int? page, double? minPrice, double? maxPrice, int[]? categoryIds, string[]? priceRanges)
        {
            int _CategoryId = id   ?? 0;
            ViewBag.CategoryId = _CategoryId;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.SelectedCategoryIds = categoryIds ?? Array.Empty<int>();
            ViewBag.SelectedPriceRanges = priceRanges ?? Array.Empty<string>();

            var productsQuery = db.Products.AsQueryable();
            if (_CategoryId > 0)
            {
                productsQuery = productsQuery.Where(item => item.CategoryId == _CategoryId);
            }
            if (categoryIds != null && categoryIds.Any(categoryId => categoryId > 0))
            {
                productsQuery = productsQuery.Where(item => categoryIds.Contains(item.CategoryId));
            }
            productsQuery = ApplyPriceFilter(productsQuery, priceRanges);
            if (minPrice.HasValue)
            {
                productsQuery = productsQuery.Where(item => item.Price * (1 - item.Discount / 100) >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                productsQuery = productsQuery.Where(item => item.Price * (1 - item.Discount / 100) <= maxPrice.Value);
            }

            List<ItemProduct> products = productsQuery.OrderByDescending(item => item.Id).ToList();
            //Phân trang
            int pageSize = 12;//Số lượng bản ghi trên mỗi trang
            int pageNumber = (page ?? 1);//Nếu page = null thả gán giá trị 1
            return View(products.ToPagedList(pageNumber, pageSize));    
            
        }

        private IQueryable<ItemProduct> ApplyPriceFilter(IQueryable<ItemProduct> products, string[]? priceRanges)
        {
            if (priceRanges == null || priceRanges.Length == 0)
            {
                return products;
            }

            return products.Where(product =>
                (priceRanges.Contains("under500") && product.Price * (1 - product.Discount / 100) < 500000) ||
                (priceRanges.Contains("500to1m") && product.Price * (1 - product.Discount / 100) >= 500000 && product.Price * (1 - product.Discount / 100) <= 1000000) ||
                (priceRanges.Contains("over1m") && product.Price * (1 - product.Discount / 100) > 1000000));
        }

        public IActionResult Detail(int? id)
        {
            int _ProductId = id ?? 0;
            ViewBag.ProductId = _ProductId;
            //Lấy thông tin chi tiết sản phẩm từ CSDL
            ItemProduct product = db.Products
                .Where(item => item.Id == _ProductId)
                .Select(item => new ItemProduct
                {
                    Id = item.Id,
                    CategoryId = (int?)item.CategoryId ?? 0,
                    Name = item.Name,
                    Description = item.Description,
                    Content = item.Content,
                    Hot = (int?)item.Hot ?? 0,
                    Photo = item.Photo,
                    Price = (double?)item.Price ?? 0,
                    Discount = (double?)item.Discount ?? 0,
                    Stock = item.Stock
                })
                .FirstOrDefault();
            if (product == null)
            {
                return NotFound();
            }

            var ratings = db.Rates
                .Where(rating => rating.ProductId == _ProductId)
                .Select(rating => new ProductReviewViewModel
                {
                    CustomerName = db.Customers
                        .Where(customer => customer.Id == rating.CustomerId)
                        .Select(customer => customer.Name)
                        .FirstOrDefault() ?? "Customer",
                    Star = (int?)rating.Star ?? 0,
                    Comment = rating.Comment ?? string.Empty,
                    Created = (DateTime?)rating.Created ?? DateTime.MinValue
                })
                .ToList();
            ViewBag.AverageRating = ratings.Count == 0 ? 0 : ratings.Average(rating => rating.Star);
            ViewBag.RatingCount = ratings.Count;
            ViewBag.ProductReviews = ratings.OrderByDescending(rating => rating.Created).ToList();
            ViewBag.SoldQuantity = db.OrdersDetail
                .Where(detail => detail.ProductId == _ProductId)
                .Sum(detail => (int?)detail.Quantity) ?? 0;
            return View(product);
        }

        [HttpPost]
        public IActionResult Rate(int id, int star, string comment, int? orderId)
        {
            if (!int.TryParse(HttpContext.Session.GetString("Customer_Id"), out var customerId))
            {
                return RedirectToAction("Login", "Account");
            }

            var completedOrder = db.OrdersDetail
                .Join(db.Orders.Where(order => order.CustomerId == customerId && order.Status == 3), detail => detail.OrderId, order => order.Id, (detail, order) => detail)
                .FirstOrDefault(detail => detail.ProductId == id && (!orderId.HasValue || detail.OrderId == orderId.Value));

            if (star < 1 || star > 5 || !db.Products.Any(product => product.Id == id) || completedOrder == null)
            {
                return Forbid();
            }

            var rating = db.Rates.FirstOrDefault(item => item.ProductId == id && item.CustomerId == customerId);
            if (rating == null)
            {
                rating = new ItemRating { ProductId = id, CustomerId = customerId };
                db.Rates.Add(rating);
            }
            rating.Star = star;
            rating.Comment = (comment ?? string.Empty).Trim();
            rating.Created = DateTime.Now;
            db.SaveChanges();
            TempData["RatingSuccess"] = "Thank you for rating this product.";

            return RedirectToAction("Detail", new { id });
        }
    }
}
