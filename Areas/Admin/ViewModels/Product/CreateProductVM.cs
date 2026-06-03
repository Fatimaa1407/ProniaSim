using Simulation4.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Simulation4.Areas.Admin.ViewModels.Product
{
    public record CreateProductVM
    {
        [Required(ErrorMessage ="Name is required")]
        [StringLength(30,ErrorMessage ="Name can not exceed 30 characters")]
        [MinLength(3,ErrorMessage ="Name must contain min 3 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage ="Price is required")]
        [Range(0,1000000,ErrorMessage ="Price can not negative")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [StringLength(30, ErrorMessage = "Description can not exceed 30 characters")]
        [MinLength(3, ErrorMessage = "Description must contain min 3 characters")]
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
    
        public IFormFile ImageFile { get; set; }
        [Required(ErrorMessage ="Category is required")]
        public int CategoryId { get; set; }
    }
}
