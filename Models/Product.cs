using System.ComponentModel.DataAnnotations.Schema;

namespace Simulation4.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        public Category Category { get; set; }
        public int CategoryId { get; set; }
    }
}
