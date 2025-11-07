using System.ComponentModel.DataAnnotations;

namespace CinemaProject.ViewModels
{
    public class RegisterVM
    {


        //[Required]
        //public string Name { get; set; } = string.Empty;


        //[Required, EmailAddress]
        //public string Email { get; set; } = string.Empty;
        //[Required]
        //public string UserName { get; set; } = string.Empty;
        //[Required, DataType(DataType.Password)]
        //public string Password { get; set; } = string.Empty;
        //[Required, DataType(DataType.Password), Compare(nameof(Password))]
        //public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm Password is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
