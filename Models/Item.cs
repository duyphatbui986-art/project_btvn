namespace project_btvn.Models
{
    public class Item
    {
        //thong tin san pham
        public ItemProduct ProductRecord { get; set; }
        //so luong
        public int Quantity { get; set; }
        public string Color { get; set; } // Thuộc tính lưu màu
        public string Size { get; set; }  // Thuộc tính lưu size
    }
}
