using Microsoft.EntityFrameworkCore;
using project_btvn.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace project_btvn.Models
{
    [Table("Categories")]
    public class ItemCategory
        
    {
        [Key]
        public int CategoryId { get; set; }
        public int ParentId {  get; set; }
        public string Name { get; set; }
        public int DisplayHomePage { get; set; }
    }
}
