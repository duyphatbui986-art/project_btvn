using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace project_btvn.Models
{
    [Table("MenuUser")]
    public class ItemMenuUser
    {
        [Key]
        public int Id { get; set; }
        public int MenuId { get; set; }
        public int UserId { get; set; }
    }
}
