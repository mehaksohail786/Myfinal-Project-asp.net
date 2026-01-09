using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class CatagoriesModel
    {
        [Key]
        public int CId { get; set; }
        [Required]
        [MinLength(5)]
        public string CatagoryName { get; set; }
    }
}