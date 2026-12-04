using Newtonsoft.Json;

using project_btvn.Models;
namespace project.Helper
{
    public class MyClass
    {
        public static MyDbContext db = new MyDbContext();
        public static string GetConnectionString()
        {
            //tạo đối tượng để kết nối được vào file appsettings.json
            var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            string strConnectionString = config.GetConnectionString("MyConnectionString");
            return strConnectionString;
        }
        public static List<ItemAdv> GetAdv(int _Position)
        {
            List<ItemAdv> rows = db.Adv.Where(item => item.Position == _Position).ToList();
            return rows != null ? rows : new List<ItemAdv>();
        }
    }
}
