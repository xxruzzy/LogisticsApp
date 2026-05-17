using System.ComponentModel.DataAnnotations;

namespace LogisticsApp.Models
{
    public class Listing
    {
        public int Id { get; set; }

        [Required, Display(Name = "ტვირთის სახელი")]
        public string CargoName { get; set; } = string.Empty;

        [Required, Display(Name = "გამგზავრების ქვეყანა")]
        public string FromCountry { get; set; } = string.Empty;

        [Required, Display(Name = "გამგზავრების ქალაქი")]
        public string FromCity { get; set; } = string.Empty;

        [Required, Display(Name = "დანიშნულების ქვეყანა")]
        public string ToCountry { get; set; } = string.Empty;

        [Required, Display(Name = "დანიშნულების ქალაქი")]
        public string ToCity { get; set; } = string.Empty;

        [Required, Display(Name = "წონა (ტონა)")]
        public double Weight { get; set; }

        [Required, Display(Name = "ფასი (₾)")]
        public decimal Price { get; set; }

        [Required, Display(Name = "მისაბმელის ტიპი")]
        public string TrailerType { get; set; } = string.Empty;

        [Required, Display(Name = "საკონტაქტო")]
        public string ContactInfo { get; set; } = string.Empty;

        [Display(Name = "დამატებითი ინფო")]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string DispatcherId { get; set; } = string.Empty;
        public string? DispatcherCompany { get; set; }
    }
}