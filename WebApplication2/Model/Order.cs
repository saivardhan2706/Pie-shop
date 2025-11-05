using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Model
{
    public class Order
    {
        [BindNever]
        public int OrderId { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }

        [Required(ErrorMessage ="Please enter your First Name")]
        [Display(Name ="First Name")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your Last Name")]
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your Address")]
        [Display(Name = "Address Line 1")]
        [StringLength(100)]
        public string AddressLine1 { get; set; } = string.Empty;

        [Display(Name = "Address Line 2")]
        public string AddressLine2 { get; set; }

        [Required(ErrorMessage = "Please enter your Pin Code")]
        [Display(Name = "Pin Code")]
        [StringLength(10,MinimumLength =6)]
        public string PinCode { get; set; } = string.Empty;

        [Required(ErrorMessage ="Please enter your City")]
        [StringLength(50)]
        public string City {  get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your State")]
        [StringLength(10)]
        public string? State {  get; set; }

        [Required(ErrorMessage = "Please enter your Country")]
        [StringLength(10)]
        public string Country {  get; set; } = string.Empty;

        [Required(ErrorMessage ="please enter valid phone number")]
        [StringLength(10)]

        public string PhoneNumber {  get; set; } = string.Empty;

        [Required]

        public string Email {  get; set; } = string.Empty;

        public decimal OrderTotal { get; set; }

        public DateTime OrderPlaced { get; set; }
    }
}
