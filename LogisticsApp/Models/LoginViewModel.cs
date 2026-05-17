using System.ComponentModel.DataAnnotations;

namespace LogisticsApp.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "სავალდებულოა")]
        [Display(Name = "პირადი ნომერი")]
        public string PersonalId { get; set; } = string.Empty;

        [Required(ErrorMessage = "სავალდებულოა")]
        [DataType(DataType.Password)]
        [Display(Name = "პაროლი")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "დამახსოვრება")]
        public bool RememberMe { get; set; }
    }
}