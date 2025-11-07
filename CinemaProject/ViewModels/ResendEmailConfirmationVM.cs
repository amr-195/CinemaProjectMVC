using System.ComponentModel.DataAnnotations;
namespace CinemaProject.ViewModels
{
    public class ResendEmailConfirmationVM
    {
        [Required]
        public string UserNameOREmail { get; set; } = string.Empty;
    }
}
