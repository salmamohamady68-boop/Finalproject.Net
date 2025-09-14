using System.ComponentModel.DataAnnotations;

namespace Finalproject.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public string Description { get; set; }


        public ICollection<Product> Products { get; set; }
    }
}
 
