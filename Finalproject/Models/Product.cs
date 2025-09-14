using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Finalproject.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required, MaxLength(20)]
        public string Title { get; set; }

        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string Description { get; set; }

        [Required]
        public int Quantity { get; set; }

        public string ImagePath { get; set; }

     
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
