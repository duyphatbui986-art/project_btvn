using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace project_btvn.Models
{
    public class Cart
    {
        protected static readonly MyDbContext db = new MyDbContext();

        public static T GetObjectFromJson<T>(ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }

        public static List<Item> GetCart(ISession session)
        {
            List<Item> cart = Cart.GetObjectFromJson<List<Item>>(session, "cart");
            return cart;
        }

        public static void CartAdd(ISession session, int id, int quantity = 1, string color = "", string size = "")
        {
            string json_cart = session.GetString("cart");
            List<Item> cart = new List<Item>();
            if (!String.IsNullOrEmpty(json_cart))
            {
                cart = JsonConvert.DeserializeObject<List<Item>>(json_cart);
            }

            // Nếu sản phẩm cùng ID, cùng màu và cùng size thì cộng dồn số lượng
            var existingItem = cart.FirstOrDefault(m => m.ProductRecord.Id == id && m.Color == color && m.Size == size);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                MyDbContext db = new MyDbContext();
                ItemProduct product = db.Products.Find(id);
                if (product != null)
                {
                    cart.Add(new Item
                    {
                        ProductRecord = product,
                        Quantity = quantity,
                        Color = color,
                        Size = size
                    });
                }
            }
            session.SetString("cart", JsonConvert.SerializeObject(cart));
        }
        public static void CartRemove(ISession session, int id)
        {
            List<Item> cart = Cart.GetObjectFromJson<List<Item>>(session, "cart");
            if (cart != null)
            {
                int index = isExist(session, id);
                if (index != -1)
                {
                    cart.RemoveAt(index);
                    session.SetString("cart", JsonConvert.SerializeObject(cart));
                }
            }
        }

        public static void CartDestroy(ISession session)
        {
            List<Item> cart = new List<Item>();
            session.SetString("cart", JsonConvert.SerializeObject(cart));
        }

        public static void CartUpdate(ISession session, int id, int quantity)
        {
            List<Item> cart = Cart.GetObjectFromJson<List<Item>>(session, "cart");
            if (cart == null) return;

            for (int i = 0; i < cart.Count; i++)
            {
                if (cart[i]?.ProductRecord != null && cart[i].ProductRecord.Id == id)
                {
                    cart[i].Quantity = quantity;
                }
            }
            session.SetString("cart", JsonConvert.SerializeObject(cart));
        }

        private static int isExist(ISession session, int id)
        {
            List<Item> cart = Cart.GetObjectFromJson<List<Item>>(session, "cart");
            if (cart == null) return -1;

            for (int i = 0; i < cart.Count; i++)
            {
                if (cart[i]?.ProductRecord != null && cart[i].ProductRecord.Id == id)
                {
                    return i;
                }
            }
            return -1;
        }

        public static double CartTotal(ISession session)
        {
            List<Item> items_cart = Cart.GetCart(session);
            if (items_cart != null)
            {
                double total = 0;
                foreach (var item in items_cart)
                {
                    if (item?.ProductRecord != null)
                    {
                        double priceAfterDiscount = item.ProductRecord.Price - (item.ProductRecord.Price * item.ProductRecord.Discount) / 100;
                        total += item.Quantity * priceAfterDiscount;
                    }
                }
                return total;
            }
            return 0;
        }

        public static int CartCheckOut(ISession session, int customer_id)
        {
            MyDbContext db = new MyDbContext();
            List<Item> _cart = Cart.GetCart(session);
            if (_cart == null || _cart.Count == 0) return 0;

            ItemOrder _RecordOrder = new ItemOrder();
            _RecordOrder.CustomerId = customer_id;
            _RecordOrder.Create = DateTime.Now;
            _RecordOrder.Price = _cart.Where(tbl => tbl?.ProductRecord != null)
                                      .Sum(tbl => (tbl.ProductRecord.Price - (tbl.ProductRecord.Price * tbl.ProductRecord.Discount) / 100) * tbl.Quantity);
            db.Orders.Add(_RecordOrder);
            db.SaveChanges();

            int order_id = _RecordOrder.Id;
            foreach (var item in _cart)
            {
                if (item?.ProductRecord != null)
                {
                    ItemOrderDetail _RecordOrdersDetail = new ItemOrderDetail();
                    _RecordOrdersDetail.OrderId = order_id;
                    _RecordOrdersDetail.ProductId = item.ProductRecord.Id;
                    _RecordOrdersDetail.Price = item.ProductRecord.Price - (item.ProductRecord.Price * item.ProductRecord.Discount) / 100;
                    _RecordOrdersDetail.Quantity = item.Quantity;
                    // Nếu bảng OrdersDetail có lưu màu và size, bạn có thể gán thêm ở đây nếu cần:
                    // _RecordOrdersDetail.Color = item.Color;
                    // _RecordOrdersDetail.Size = item.Size;

                    db.OrdersDetail.Add(_RecordOrdersDetail);
                }
            }
            db.SaveChanges();

            // Xóa giỏ hàng sau khi đặt thành công
            Cart.CartDestroy(session);

            return order_id; // Trả về ID đơn hàng để phục vụ việc hiển thị trang thành công
        }

        public static int CartQuantity(ISession session)
        {
            List<Item> items_cart = Cart.GetCart(session);
            return items_cart?.Where(item => item?.ProductRecord != null).Sum(item => item.Quantity) ?? 0;
        }
    }
}