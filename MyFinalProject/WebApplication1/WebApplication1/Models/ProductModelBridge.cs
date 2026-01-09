using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ProductModelBridge
    {
        [Key]
        public int PId { get; set; }
        [Required]
        [MinLength(5)]
        public string ProductName { get; set; }
        [Required]
        [MinLength(10)]
        public string ProductDescription { get; set; }
        [Required]
        [DataType(DataType.Currency)]
        public int ProductPrice { get; set; }
        [Required]
        public int CatagoryId { get; set; }
        [Required]
        public IFormFile ProductImage { get; set; }


    }
}
