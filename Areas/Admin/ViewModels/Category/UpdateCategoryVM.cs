using System.ComponentModel.DataAnnotations;

namespace Simulation4.Areas.Admin.ViewModels.Category
{
    public record UpdateCategoryVM
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(30, ErrorMessage = "Name can not exceed 30 characters")]
        [MinLength(3, ErrorMessage = "Name must contain min 3 characters")]
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
