using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace project_btvn.Models
{
    [Table("Rating")]
    public class ItemRating
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Star { get; set; }
        public int CustomerId { get; set; }
        public string Comment { get; set; }
        public DateTime Created { get; set; }
    }

public class ProductReviewViewModel
{
    public string CustomerName { get; set; }
    public int Star { get; set; }
    public string Comment { get; set; }
    public DateTime Created { get; set; }
}
}
