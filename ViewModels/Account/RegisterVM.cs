using System.ComponentModel.DataAnnotations;

namespace Simulation4.ViewModels.Account
{
    public record RegisterVM
    {
        [Required(ErrorMessage ="Username is required")]
      
        public string Username { get; set; }
        [Required(ErrorMessage = "Name is required")]
   
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required")]
      
        public string Surname { get; set; }
        [Required(ErrorMessage ="Email is required")]
        [EmailAddress(ErrorMessage = "Email is not valid")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Compare("Password",ErrorMessage ="Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
