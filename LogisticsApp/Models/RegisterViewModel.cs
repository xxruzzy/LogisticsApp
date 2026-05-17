using System.ComponentModel.DataAnnotations;

namespace LogisticsApp.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "სავალდებულოა")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "პირადი ნომერი უნდა იყოს ზუსტად 11 სიმბოლო")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "პირადი ნომერი მხოლოდ ციფრებისგან უნდა შედგებოდეს")]
        [Display(Name = "პირადი ნომერი")]
        public string PersonalId { get; set; } = string.Empty;

        [Required(ErrorMessage = "სავალდებულოა")]
        [DataType(DataType.Password)]
        [Display(Name = "პაროლი")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "სავალდებულოა")]
        [DataType(DataType.Password)]
        [Display(Name = "პაროლის დადასტურება")]
        [Compare("Password", ErrorMessage = "პაროლები არ ემთხვევა")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "სავალდებულოა")]
        [Display(Name = "მომხმარებლის ტიპი")]
        public string Role { get; set; } = string.Empty;

        [Display(Name = "კომპანიის სახელი")]
        public string? CompanyName { get; set; }
    }
}