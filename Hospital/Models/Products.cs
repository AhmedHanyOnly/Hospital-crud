using System.ComponentModel.DataAnnotations;
namespace Hospital.Models
{
    public class Products
    {

        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public decimal Price { get; set; }

        public IFormFile? File { get; set; }
        public string? Path { get; set; }


    }
}
