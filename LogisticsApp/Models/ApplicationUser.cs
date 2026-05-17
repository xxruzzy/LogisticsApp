using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace LogisticsApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string PersonalId { get; set; } = string.Empty;

        public string? CompanyName { get; set; }
    }


}